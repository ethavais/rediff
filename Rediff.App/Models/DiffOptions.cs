namespace Rediff.App.Models;

public class DiffOptions
{
    public bool IgnoreWhitespace { get; set; }
    public int ContextLines { get; set; } = 3;
    public bool ShowWordDiff { get; set; } // Note: Parsing word-diff is hard, maybe ignore for MVP or use --word-diff=plain
}
