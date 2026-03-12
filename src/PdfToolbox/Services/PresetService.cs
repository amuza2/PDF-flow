using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using PdfToolbox.Models;

namespace PdfToolbox.Services;

public interface IPresetService
{
    Task<List<UserPreset>> GetPresetsAsync(PresetType? type = null);
    Task<UserPreset?> GetPresetByIdAsync(string id);
    Task<bool> SavePresetAsync(UserPreset preset);
    Task<bool> DeletePresetAsync(string id);
    Task<bool> UpdateLastUsedAsync(string id);
}

public class PresetService : IPresetService
{
    private readonly string _presetsFilePath;
    private List<UserPreset> _presets = new();

    public PresetService()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "PdfToolbox"
        );

        if (!Directory.Exists(appDataPath))
        {
            Directory.CreateDirectory(appDataPath);
        }

        _presetsFilePath = Path.Combine(appDataPath, "presets.json");
        LoadPresetsAsync().Wait();
    }

    private async Task LoadPresetsAsync()
    {
        try
        {
            if (File.Exists(_presetsFilePath))
            {
                var json = await File.ReadAllTextAsync(_presetsFilePath);
                _presets = JsonSerializer.Deserialize<List<UserPreset>>(json) ?? new List<UserPreset>();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading presets: {ex.Message}");
            _presets = new List<UserPreset>();
        }
    }

    private async Task SavePresetsToFileAsync()
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            var json = JsonSerializer.Serialize(_presets, options);
            await File.WriteAllTextAsync(_presetsFilePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving presets: {ex.Message}");
        }
    }

    public Task<List<UserPreset>> GetPresetsAsync(PresetType? type = null)
    {
        var presets = type.HasValue
            ? _presets.Where(p => p.Type == type.Value).ToList()
            : _presets.ToList();

        return Task.FromResult(presets.OrderByDescending(p => p.LastUsed).ToList());
    }

    public Task<UserPreset?> GetPresetByIdAsync(string id)
    {
        var preset = _presets.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(preset);
    }

    public async Task<bool> SavePresetAsync(UserPreset preset)
    {
        try
        {
            var existing = _presets.FirstOrDefault(p => p.Id == preset.Id);
            if (existing != null)
            {
                _presets.Remove(existing);
            }

            _presets.Add(preset);
            await SavePresetsToFileAsync();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving preset: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> DeletePresetAsync(string id)
    {
        try
        {
            var preset = _presets.FirstOrDefault(p => p.Id == id);
            if (preset != null)
            {
                _presets.Remove(preset);
                await SavePresetsToFileAsync();
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting preset: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> UpdateLastUsedAsync(string id)
    {
        try
        {
            var preset = _presets.FirstOrDefault(p => p.Id == id);
            if (preset != null)
            {
                preset.LastUsed = DateTime.Now;
                await SavePresetsToFileAsync();
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating preset: {ex.Message}");
            return false;
        }
    }
}
