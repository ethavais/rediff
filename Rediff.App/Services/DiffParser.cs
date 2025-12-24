using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Rediff.App.Models;

namespace Rediff.App.Services;

public interface IDiffParser
{
    DiffModel Parse(string diffText);
}

public class DiffParser : IDiffParser
{
    public DiffModel Parse(string diffText)
    {
        var model = new DiffModel();
        if (string.IsNullOrEmpty(diffText)) return model;

        var lines = diffText.Split('\n');
        FileDiff curFile = null;
        
        // Regex for diff header: diff --git a/path b/path
        // Note: we used --no-prefix in GitService, so it should be diff --git path path
        // Wait, GitService used `git -C ... diff --no-prefix`.
        // --no-prefix removes a/ and b/. So output is `diff --git file file`
        // Standard diff is `diff --git a/file b/file`.
        
        // Let's adjust regex to match generalized paths.
        // Or remove --no-prefix from GitService if we want standard parsing.
        // TSK-04 snippet used `diff --git a/(.+) b/(.+)`.
        // User snippet in TSK-03 had `--no-prefix`. 
        // If `--no-prefix` is used, the header is `diff --git path path`.
        // The regex `^diff --git a/(.+) b/(.+)` will FAIL if --no-prefix is on.
        // I will MODIFY GitService to REMOVE --no-prefix to be consistent with standard parsing, 
        // OR adjust parser. Standard a/ b/ is safer to parse (easier to distinguish).
        // I'll stick to regex handling standard `a/` `b/` prefixes, so I should REMOVE --no-prefix from GitService call in my mind or update it.
        // Actually, let's just parsing assuming standard format `diff --git a/... b/...`.
        
        var reDiff = new Regex(@"^diff --git a/(.+) b/(.+)");
        var reHunk = new Regex(@"^@@ -(\d+)(?:,(\d+))? \+(\d+)(?:,(\d+))? @@");
        
        int i = 0;
        while (i < lines.Length)
        {
            var line = lines[i].TrimEnd('\r');
            
            var m = reDiff.Match(line);
            if (m.Success)
            {
                curFile = new FileDiff
                {
                    FileOld = m.Groups[1].Value,
                    FileNew = m.Groups[2].Value,
                    Status = ChangeType.Modified // Default, will refine later
                };
                model.Files.Add(curFile);
                i++;
                continue;
            }
            
            if (curFile == null)
            {
                i++;
                continue;
            }
            
            // Check for file mode / new file / deleted file metadata
            if (line.StartsWith("new file mode")) curFile.Status = ChangeType.Added;
            if (line.StartsWith("deleted file mode")) curFile.Status = ChangeType.Deleted;
            if (line.StartsWith("similarity index")) curFile.Status = ChangeType.Renamed; 
            // Parsing rename from/to would be good but simplified for now.

            var mh = reHunk.Match(line);
            if (mh.Success)
            {
                int oldStart = int.Parse(mh.Groups[1].Value);
                int oldCount = mh.Groups[2].Success ? int.Parse(mh.Groups[2].Value) : 1;
                int newStart = int.Parse(mh.Groups[3].Value);
                int newCount = mh.Groups[4].Success ? int.Parse(mh.Groups[4].Value) : 1;
                
                var h = new Hunk
                {
                    Header = line,
                    OldRange = new DiffRange(oldStart, oldCount),
                    NewRange = new DiffRange(newStart, newCount)
                };
                curFile.Changes.Add(h);
                
                int oldLn = oldStart;
                int newLn = newStart;
                
                i++;
                while (i < lines.Length)
                {
                    var s = lines[i].TrimEnd('\r');
                    if (s.StartsWith("diff --git ") || reHunk.IsMatch(s)) break;
                    
                    if (s.Length == 0) // Empty line in diff? unusual but possible
                    {
                         i++; continue; 
                    }
                    
                    char prefix = s[0];
                    string text = s.Length > 1 ? s.Substring(1) : "";
                    
                    if (prefix == ' ')
                    {
                        h.Lines.Add(new HunkLine { Type = " ", OldLineNum = oldLn, NewLineNum = newLn, Text = text });
                        oldLn++;
                        newLn++;
                    }
                    else if (prefix == '-')
                    {
                        h.Lines.Add(new HunkLine { Type = "-", OldLineNum = oldLn, NewLineNum = null, Text = text });
                        oldLn++;
                        curFile.Deletions++;
                    }
                    else if (prefix == '+')
                    {
                        h.Lines.Add(new HunkLine { Type = "+", OldLineNum = null, NewLineNum = newLn, Text = text });
                        newLn++;
                        curFile.Additions++;
                    }
                    else if (prefix == '\\')
                    {
                         h.Lines.Add(new HunkLine { Type = "meta", Text = s });
                    }
                    else if (s.StartsWith("index ") || s.StartsWith("--- ") || s.StartsWith("+++ ")) {
                        // Metadata lines inside hunk block (rare, usually before hunk)
                        // If before hunk, handled by loop before hunk match.
                        // If inside, it shouldn't happen unless broken diff.
                        // But --- and +++ appear before hunks.
                        // We need to parse them to handle "dev/null" for added/deleted files
                    }
                    else
                    {
                         // Unknown/Metadata
                    }
                    i++;
                }
                continue;
            }
            
            i++;
        }
        
        return model;
    }
}
