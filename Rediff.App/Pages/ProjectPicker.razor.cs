using Microsoft.AspNetCore.Components.Web;

namespace Rediff.App.Pages;

public partial class ProjectPicker
{
    private string path = string.Empty;
    private string? error;

    private void OpenRepo()
    {
        error = null;
        if (string.IsNullOrWhiteSpace(path)) return;

        if (Git.IsGitRepo(path))
        {
            State.RepoPath = path;
            State.NotifyStateChanged();
        }
        else
        {
            error = "Not a valid git repository (missing .git).";
        }
    }

    private void HandleKeyUp(KeyboardEventArgs e)
    {
        if (e.Key == "Enter") OpenRepo();
    }
}
