using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class UnlockPdfViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private readonly string _filePath;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _statusMessage = "Enter the password to unlock this PDF";

    [ObservableProperty]
    private bool _isProcessing;

    public UnlockPdfViewModel(IPdfService pdfService, string filePath)
    {
        _pdfService = pdfService;
        _filePath = filePath;
    }

    public async Task<string?> UnlockAsync(Window owner)
    {
        if (string.IsNullOrEmpty(Password))
        {
            StatusMessage = "Please enter a password";
            return null;
        }

        var file = await owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Unlocked PDF",
            SuggestedFileName = System.IO.Path.GetFileNameWithoutExtension(_filePath) + "_unlocked.pdf",
            FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } },
            DefaultExtension = "pdf"
        });

        if (file?.Path is null) return null;

        IsProcessing = true;
        StatusMessage = "Removing password protection...";

        try
        {
            var outputPath = file.Path.LocalPath;
            var success = await _pdfService.RemovePasswordAsync(_filePath, outputPath, Password);

            if (success)
            {
                StatusMessage = "PDF unlocked successfully";
                return outputPath;
            }

            StatusMessage = "Error: Wrong password or file cannot be unlocked";
            return null;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
            return null;
        }
        finally
        {
            IsProcessing = false;
        }
    }
}
