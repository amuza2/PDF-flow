using System;

namespace PdfToolbox.Models;

public enum HistoryActionType
{
    DocumentOpened,
    PageRotated,
    PageDeleted,
    PagesReordered,
    PagesExtracted,
    DocumentCompressed,
    PasswordSet,
    PasswordRemoved,
    MetadataUpdated
}

public class HistoryEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public HistoryActionType ActionType { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;

    /// <summary>
    /// Path to the snapshot file that can restore this state.
    /// </summary>
    public string SnapshotPath { get; set; } = string.Empty;

    /// <summary>
    /// Whether this is the current active state in the history.
    /// </summary>
    public bool IsCurrent { get; set; }
}
