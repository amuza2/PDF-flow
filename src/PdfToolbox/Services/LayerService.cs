using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using PdfToolbox.Models;

namespace PdfToolbox.Services;

public class LayerService : INotifyPropertyChanged
{
    public ObservableCollection<DocumentLayer> Layers { get; } = new();

    public bool HasLayers => Layers.Count > 0;
    public bool HasVisibleLayers => Layers.Any(l => l.IsVisible);

    public void AddLayer(DocumentLayer layer)
    {
        layer.PropertyChanged += OnLayerPropertyChanged;
        Layers.Add(layer);
        OnPropertyChanged(nameof(HasLayers));
        OnPropertyChanged(nameof(HasVisibleLayers));
        LayersChanged?.Invoke(this, EventArgs.Empty);
    }

    public void RemoveLayer(string id)
    {
        var layer = Layers.FirstOrDefault(l => l.Id == id);
        if (layer != null)
        {
            layer.PropertyChanged -= OnLayerPropertyChanged;
            Layers.Remove(layer);
            OnPropertyChanged(nameof(HasLayers));
            OnPropertyChanged(nameof(HasVisibleLayers));
            LayersChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void ToggleVisibility(string id)
    {
        var layer = Layers.FirstOrDefault(l => l.Id == id);
        if (layer != null)
        {
            layer.IsVisible = !layer.IsVisible;
        }
    }

    public void MoveLayerUp(string id)
    {
        var index = IndexOf(id);
        if (index > 0)
        {
            Layers.Move(index, index - 1);
            LayersChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void MoveLayerDown(string id)
    {
        var index = IndexOf(id);
        if (index >= 0 && index < Layers.Count - 1)
        {
            Layers.Move(index, index + 1);
            LayersChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Clear()
    {
        foreach (var layer in Layers)
            layer.PropertyChanged -= OnLayerPropertyChanged;
        Layers.Clear();
        OnPropertyChanged(nameof(HasLayers));
        OnPropertyChanged(nameof(HasVisibleLayers));
        LayersChanged?.Invoke(this, EventArgs.Empty);
    }

    private int IndexOf(string id)
    {
        for (int i = 0; i < Layers.Count; i++)
        {
            if (Layers[i].Id == id)
                return i;
        }
        return -1;
    }

    private void OnLayerPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DocumentLayer.IsVisible))
        {
            OnPropertyChanged(nameof(HasVisibleLayers));
            LayersChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Raised whenever layers change (added, removed, reordered, visibility toggled).
    /// Used to trigger thumbnail re-render.
    /// </summary>
    public event EventHandler? LayersChanged;

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
