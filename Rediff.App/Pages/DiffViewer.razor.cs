using Microsoft.JSInterop;
using Rediff.App.Models;
using System.Text.Json;

namespace Rediff.App.Pages;

public partial class DiffViewer
{
    private FileDiff? selectedFile;

    protected override void OnInitialized()
    {
        if (State.CurrentDiff?.Files.Any() == true)
        {
            selectedFile = State.CurrentDiff.Files.First();
        }
    }

    private void SelectFile(FileDiff file)
    {
        selectedFile = file;
    }

    private async Task CopyJson()
    {
        if (State.CurrentDiff == null) return;

        var json = JsonSerializer.Serialize(State.CurrentDiff, new JsonSerializerOptions { WriteIndented = true });
        await JS.InvokeVoidAsync("navigator.clipboard.writeText", json);
    }

    private async Task CopyPatch()
    {
        if (State.CurrentDiff != null && !string.IsNullOrEmpty(State.CurrentDiff.RawDiff))
        {
            await JS.InvokeVoidAsync("navigator.clipboard.writeText", State.CurrentDiff.RawDiff);
        }
    }
}
