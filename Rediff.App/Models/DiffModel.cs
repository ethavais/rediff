using System.Collections.Generic;

namespace Rediff.App.Models;

public class DiffModel
{
    public string RawDiff { get; set; } = string.Empty;
    public List<FileDiff> Files { get; set; } = new();
}

public class FileDiff
{
    public string FileOld { get; set; } = string.Empty;
    public string FileNew { get; set; } = string.Empty;
    public ChangeType Status { get; set; }
    public List<Hunk> Changes { get; set; } = new();
    public int Additions { get; set; }
    public int Deletions { get; set; }
}

public enum ChangeType { Modified, Added, Deleted, Renamed }

public class Hunk
{
    public string Header { get; set; } = string.Empty;
    public DiffRange OldRange { get; set; } = new(0, 0);
    public DiffRange NewRange { get; set; } = new(0, 0);
    public List<HunkLine> Lines { get; set; } = new();
}

public class HunkLine
{
    public string Type { get; set; } = " "; // " ", "+", "-", "meta"
    public int? OldLineNum { get; set; }
    public int? NewLineNum { get; set; }
    public string Text { get; set; } = string.Empty;
}

public record DiffRange(int Start, int Count);
