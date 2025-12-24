namespace Rediff.App.Pages;

public partial class Index : IDisposable
{
    protected override void OnInitialized()
    {
        State.OnChange += StateHasChanged;
    }

    public void Dispose()
    {
        State.OnChange -= StateHasChanged;
    }

    private void ResetRepo()
    {
        State.RepoPath = string.Empty;
        State.CurrentDiff = null;
    }
}
