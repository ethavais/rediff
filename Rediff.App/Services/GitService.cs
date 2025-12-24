using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using LibGit2Sharp;

namespace Rediff.App.Services;

public interface IGitService
{
    bool IsGitRepo(string path);
    List<string> ListBranches(string path);
    Task<string> GetDiffRawAsync(string repoPath, string baseRef, string headRef, string extraArgs = "");
}

public class GitService : IGitService
{
    public bool IsGitRepo(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return false;
        return Repository.IsValid(path);
    }

    public List<string> ListBranches(string path)
    {
        var branches = new List<string>();
        if (!IsGitRepo(path)) return branches;

        using var repo = new Repository(path);
        foreach (var b in repo.Branches)
        {
            branches.Add(b.FriendlyName);
        }
        return branches;
    }

    public async Task<string> GetDiffRawAsync(string repoPath, string baseRef, string headRef, string extraArgs = "")
    {
        // Using "..." merging semantics (merge-base) as default if not specified in logic
        // But the command below computes diff between two commits strictly if passed as A..B or A...B
        // The user snippet used specific args.
        
        // Ensure arguments are safe? Git is robust but injection is possible if ref names are malicious.
        // Assuming trusted input for now.
        
        var psi = new ProcessStartInfo("git", $" -C \"{repoPath}\" diff --no-prefix {baseRef}...{headRef} {extraArgs}")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8, // Important for diffs
            StandardErrorEncoding = System.Text.Encoding.UTF8
        };
        
        var p = Process.Start(psi);
        if (p == null) throw new Exception("Failed to start git process");

        var output = await p.StandardOutput.ReadToEndAsync();
        var err = await p.StandardError.ReadToEndAsync();
        await p.WaitForExitAsync();

        if (p.ExitCode != 0)
        {
            // If output is empty, it's an error. Sometimes git diff returns 1 on changes? 
            // No, git diff returns 1 if differences found implies --exit-code. Default is 0 even with diffs.
            // If exit code != 0, it might be an error or just diffs found if config set.
            // But standard git diff returns 0.
            
            if (!string.IsNullOrEmpty(err))
               throw new Exception("git diff error: " + err);
        }
        
        return output;
    }
}
