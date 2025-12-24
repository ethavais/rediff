namespace Rediff.App.Pages;

public partial class BranchSelect
{
    private List<string> branches = new();
    private string? error;

    protected override void OnInitialized()
    {
        LoadBranches();
    }

    private void LoadBranches()
    {
        try
        {
            if (string.IsNullOrEmpty(State.RepoPath)) return;

            branches = Git.ListBranches(State.RepoPath);
            if (string.IsNullOrEmpty(State.HeadRef) && branches.Count > 0)
            {
                State.HeadRef = branches.Contains("master") ? "master" : branches.Contains("main") ? "main" : branches.FirstOrDefault() ?? string.Empty;
            }
            if (string.IsNullOrEmpty(State.BaseRef) && branches.Count > 0)
            {
                // Default base ref logic if needed
            }
        }
        catch (Exception ex)
        {
            error = ex.Message;
            Console.WriteLine($"[BranchSelect] LoadBranches Error: {ex}");
        }
    }

    private void Swap()
    {
        var temp = State.BaseRef;
        State.BaseRef = State.HeadRef;
        State.HeadRef = temp;
    }

    private async Task CreateDiff()
    {
        Console.WriteLine("[BranchSelect] CreateDiff clicked.");
        error = null;
        State.IsLoading = true;
        State.NotifyStateChanged(); // Explicitly notify to update UI (spinner)

        // Force UI update delay to ensure spinner renders? 
        // Sometimes synchronous blocking prevents rendering if not careful, 
        // but this is async so it should be fine.
        await Task.Delay(1);

        try
        {
            Console.WriteLine($"[BranchSelect] Repo: {State.RepoPath}, Base: {State.BaseRef}, Head: {State.HeadRef}");

            var args = "";
            if (State.Options.IgnoreWhitespace) args += " -w";
            if (State.Options.ContextLines != 3) args += $" -U{State.Options.ContextLines}";

            Console.WriteLine($"[BranchSelect] Args: {args}");

            if (Git == null) throw new InvalidOperationException("GitService is null");
            if (Parser == null) throw new InvalidOperationException("DiffParser is null");

            var diffText = await Git.GetDiffRawAsync(State.RepoPath, State.BaseRef, State.HeadRef, args);
            Console.WriteLine($"[BranchSelect] Diff length: {diffText?.Length ?? 0}");

            var model = Parser.Parse(diffText ?? string.Empty);
            model.RawDiff = diffText ?? string.Empty;

            State.CurrentDiff = model;
            Console.WriteLine("[BranchSelect] Diff updated in State.");
        }
        catch (Exception ex)
        {
            error = ex.Message;
            Console.WriteLine($"[BranchSelect] Error: {ex}");
        }
        finally
        {
            State.IsLoading = false;
            State.NotifyStateChanged();
        }
    }
}
