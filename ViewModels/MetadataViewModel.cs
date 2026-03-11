using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using PdfToolbox.Services;

namespace PdfToolbox.ViewModels;

public partial class MetadataViewModel : ViewModelBase
{
    private readonly IPdfService _pdfService;
    private readonly string _filePath;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _author = string.Empty;

    [ObservableProperty]
    private string _subject = string.Empty;

    [ObservableProperty]
    private string _keywords = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public MetadataViewModel(IPdfService pdfService, string filePath, string? title, string? author, string? subject, string? keywords)
    {
        _pdfService = pdfService;
        _filePath = filePath;
        Title = title ?? string.Empty;
        Author = author ?? string.Empty;
        Subject = subject ?? string.Empty;
        Keywords = keywords ?? string.Empty;
    }

    public async Task<bool> SaveAsync()
    {
        StatusMessage = "Saving metadata...";
        var result = await _pdfService.UpdateMetadataAsync(_filePath, Title, Author, Subject, Keywords);
        StatusMessage = result ? "Metadata saved" : "Failed to save metadata";
        return result;
    }
}
