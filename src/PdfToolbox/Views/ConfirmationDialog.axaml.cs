using Avalonia.Controls;
using Avalonia.Interactivity;

namespace PdfToolbox.Views;

public partial class ConfirmationDialog : Window
{
    public bool IsConfirmed { get; private set; }

    public ConfirmationDialog()
    {
        InitializeComponent();
    }

    public ConfirmationDialog(string title, string message, string confirmText = "Confirm", bool showDontAsk = false)
        : this()
    {
        TitleText.Text = title;
        MessageText.Text = message;
        ConfirmButton.Content = confirmText;
        DontAskCheckBox.IsVisible = showDontAsk;
        Title = title;
    }

    private void ConfirmButton_OnClick(object? sender, RoutedEventArgs e)
    {
        IsConfirmed = true;
        Close(true);
    }

    private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        IsConfirmed = false;
        Close(false);
    }
}
