using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class PasswordViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private readonly string _filePath;

    [ObservableProperty]
    private string _userPassword = string.Empty;

    [ObservableProperty]
    private string _ownerPassword = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public string FileName { get; }

    public PasswordViewModel(IPdfService pdfService, string filePath)
    {
        _pdfService = pdfService;
        _filePath = filePath;
        FileName = System.IO.Path.GetFileName(filePath);
    }

    public bool HasAnyPassword => !string.IsNullOrWhiteSpace(UserPassword) || !string.IsNullOrWhiteSpace(OwnerPassword);

    public async Task<string?> ApplyAsync(Window owner)
    {
        if (!HasAnyPassword)
        {
            StatusMessage = "Please enter at least one password";
            return null;
        }

        var sp = owner.StorageProvider;
        var file = await sp.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Protected PDF",
            SuggestedFileName = System.IO.Path.GetFileNameWithoutExtension(_filePath) + "_protected.pdf",
            FileTypeChoices = new[] { new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } } },
            DefaultExtension = "pdf"
        });
        if (file?.Path is null) return null;

        StatusMessage = "Applying password protection...";
        var outputPath = file.Path.LocalPath;
        var result = await _pdfService.SetPasswordAsync(_filePath, outputPath,
            string.IsNullOrWhiteSpace(UserPassword) ? null : UserPassword,
            string.IsNullOrWhiteSpace(OwnerPassword) ? null : OwnerPassword);

        StatusMessage = result ? "Password protection applied" : "Failed to apply password";
        return result ? outputPath : null;
    }
}
