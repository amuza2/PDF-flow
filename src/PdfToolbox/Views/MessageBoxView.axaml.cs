using Avalonia.Controls;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PdfToolbox.Views;

public enum MessageBoxButtons
{
    OK,
    OKCancel,
    SaveDontSaveCancel
}

public enum MessageBoxResult
{
    None,
    OK,
    Cancel,
    Save,
    DontSave
}

public partial class MessageBoxView : Window
{
    private string _message = "";
    private MessageBoxButtons _buttons = MessageBoxButtons.OK;
    private MessageBoxResult _result = MessageBoxResult.None;

    public string Message
    {
        get => _message;
        set { _message = value; }
    }

    public MessageBoxButtons Buttons
    {
        get => _buttons;
        set { _buttons = value; }
    }

    public bool ShowSaveButton => Buttons == MessageBoxButtons.SaveDontSaveCancel;
    public bool ShowDontSaveButton => Buttons == MessageBoxButtons.SaveDontSaveCancel;
    public bool ShowCancelButton => Buttons == MessageBoxButtons.OKCancel || Buttons == MessageBoxButtons.SaveDontSaveCancel;
    public bool ShowOkButton => Buttons == MessageBoxButtons.OK || Buttons == MessageBoxButtons.OKCancel;

    public MessageBoxView()
    {
        InitializeComponent();
        DataContext = this;
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        _result = MessageBoxResult.Save;
        Close(_result);
    }

    private void DontSaveButton_Click(object? sender, RoutedEventArgs e)
    {
        _result = MessageBoxResult.DontSave;
        Close(_result);
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        _result = MessageBoxResult.Cancel;
        Close(_result);
    }

    private void OkButton_Click(object? sender, RoutedEventArgs e)
    {
        _result = MessageBoxResult.OK;
        Close(_result);
    }
}
