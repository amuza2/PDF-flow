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

public partial class MessageBoxViewModel : ObservableObject
{
    [ObservableProperty]
    private string _message = "";

    [ObservableProperty]
    private MessageBoxButtons _buttons = MessageBoxButtons.OK;

    public bool ShowSaveButton => Buttons == MessageBoxButtons.SaveDontSaveCancel;
    public bool ShowDontSaveButton => Buttons == MessageBoxButtons.SaveDontSaveCancel;
    public bool ShowCancelButton => Buttons == MessageBoxButtons.OKCancel || Buttons == MessageBoxButtons.SaveDontSaveCancel;
    public bool ShowOkButton => Buttons == MessageBoxButtons.OK || Buttons == MessageBoxButtons.OKCancel;

    partial void OnButtonsChanged(MessageBoxButtons value)
    {
        OnPropertyChanged(nameof(ShowSaveButton));
        OnPropertyChanged(nameof(ShowDontSaveButton));
        OnPropertyChanged(nameof(ShowCancelButton));
        OnPropertyChanged(nameof(ShowOkButton));
    }
}

public partial class MessageBoxView : Window
{
    private MessageBoxResult _result = MessageBoxResult.None;
    private readonly MessageBoxViewModel _viewModel;

    public string Message
    {
        get => _viewModel.Message;
        set => _viewModel.Message = value;
    }

    public MessageBoxButtons Buttons
    {
        get => _viewModel.Buttons;
        set => _viewModel.Buttons = value;
    }

    public MessageBoxView()
    {
        _viewModel = new MessageBoxViewModel();
        DataContext = _viewModel;
        InitializeComponent();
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
