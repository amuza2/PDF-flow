using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using PdfToolbox.Models;

namespace PdfToolbox.Services;

public class HistoryService : INotifyPropertyChanged, IDisposable
{
    private readonly string _snapshotDir;
    private int _currentIndex = -1;

    public ObservableCollection<HistoryEntry> Entries { get; } = new();

    public bool CanUndo => _currentIndex > 0;
    public bool CanRedo => _currentIndex < Entries.Count - 1;

    public HistoryService()
    {
        _snapshotDir = Path.Combine(Path.GetTempPath(), "PdfToolbox_History", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_snapshotDir);
    }

    /// <summary>
    /// Take a snapshot of the current file state before a destructive operation.
    /// </summary>
    public void PushSnapshot(string filePath, HistoryActionType actionType, string description)
    {
        // Remove any redo entries beyond the current position
        while (Entries.Count > _currentIndex + 1)
        {
            var removed = Entries[Entries.Count - 1];
            CleanupSnapshot(removed.SnapshotPath);
            Entries.RemoveAt(Entries.Count - 1);
        }

        // Create snapshot
        var snapshotPath = Path.Combine(_snapshotDir, $"snapshot_{Entries.Count}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        File.Copy(filePath, snapshotPath, true);

        // Mark all entries as not current
        foreach (var entry in Entries)
            entry.IsCurrent = false;

        var newEntry = new HistoryEntry
        {
            ActionType = actionType,
            Description = description,
            SnapshotPath = snapshotPath,
            IsCurrent = true
        };

        Entries.Add(newEntry);
        _currentIndex = Entries.Count - 1;

        OnPropertyChanged(nameof(CanUndo));
        OnPropertyChanged(nameof(CanRedo));
    }

    /// <summary>
    /// Undo: restore the previous snapshot file to the given file path.
    /// Returns true if undo was performed.
    /// </summary>
    public bool Undo(string filePath)
    {
        if (!CanUndo) return false;

        // Mark current as not current
        Entries[_currentIndex].IsCurrent = false;

        _currentIndex--;

        // Mark new current
        Entries[_currentIndex].IsCurrent = true;

        // Restore the snapshot
        File.Copy(Entries[_currentIndex].SnapshotPath, filePath, true);

        OnPropertyChanged(nameof(CanUndo));
        OnPropertyChanged(nameof(CanRedo));
        return true;
    }

    /// <summary>
    /// Redo: restore the next snapshot file to the given file path.
    /// Returns true if redo was performed.
    /// </summary>
    public bool Redo(string filePath)
    {
        if (!CanRedo) return false;

        // Mark current as not current
        Entries[_currentIndex].IsCurrent = false;

        _currentIndex++;

        // Mark new current
        Entries[_currentIndex].IsCurrent = true;

        // Restore the snapshot
        File.Copy(Entries[_currentIndex].SnapshotPath, filePath, true);

        OnPropertyChanged(nameof(CanUndo));
        OnPropertyChanged(nameof(CanRedo));
        return true;
    }

    /// <summary>
    /// Jump to a specific history entry by index.
    /// Returns true if the jump was performed.
    /// </summary>
    public bool JumpTo(int index, string filePath)
    {
        if (index < 0 || index >= Entries.Count || index == _currentIndex)
            return false;

        Entries[_currentIndex].IsCurrent = false;
        _currentIndex = index;
        Entries[_currentIndex].IsCurrent = true;

        File.Copy(Entries[_currentIndex].SnapshotPath, filePath, true);

        OnPropertyChanged(nameof(CanUndo));
        OnPropertyChanged(nameof(CanRedo));
        return true;
    }

    public void Clear()
    {
        foreach (var entry in Entries)
            CleanupSnapshot(entry.SnapshotPath);
        Entries.Clear();
        _currentIndex = -1;
        OnPropertyChanged(nameof(CanUndo));
        OnPropertyChanged(nameof(CanRedo));
    }

    private static void CleanupSnapshot(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); }
        catch { /* ignore cleanup errors */ }
    }

    public void Dispose()
    {
        Clear();
        try { if (Directory.Exists(_snapshotDir)) Directory.Delete(_snapshotDir, true); }
        catch { /* ignore cleanup errors */ }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
