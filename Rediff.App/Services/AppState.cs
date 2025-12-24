using System;
using Rediff.App.Models;

namespace Rediff.App.Services;

public class AppState
{
    public string RepoPath { get; set; } = string.Empty;
    public string BaseRef { get; set; } = "main";
    public string HeadRef { get; set; } = string.Empty;
    public DiffModel? CurrentDiff { get; set; }
    public bool IsLoading { get; set; }
    public DiffOptions Options { get; set; } = new();
    
    public event Action? OnChange;
    public void NotifyStateChanged() => OnChange?.Invoke();
}
