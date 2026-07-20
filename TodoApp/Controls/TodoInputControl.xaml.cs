using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Windows.Input;

namespace TodoApp.Controls;

public sealed partial class TodoInputControl : UserControl
{
    // Placeholder
    public static readonly DependencyProperty PlaceholderTextProperty =
        DependencyProperty.Register(nameof(PlaceholderText), typeof(string),
            typeof(TodoInputControl), new PropertyMetadata("Enter a task..."));
    public string PlaceholderText
    {
        get => (string)GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    // The input text
    public static readonly DependencyProperty InputTextProperty =
        DependencyProperty.Register(nameof(InputText), typeof(string),
            typeof(TodoInputControl), new PropertyMetadata(string.Empty));
    public string InputText
    {
        get => (string)GetValue(InputTextProperty);
        set => SetValue(InputTextProperty, value);
    }

    // The add button's command
    public static readonly DependencyProperty AddCommandProperty =
        DependencyProperty.Register(nameof(AddCommand), typeof(ICommand),
            typeof(TodoInputControl), new PropertyMetadata(null));
    public ICommand? AddCommand
    {
        get => (ICommand?)GetValue(AddCommandProperty);
        set => SetValue(AddCommandProperty, value);
    }

    // Constructor
    public TodoInputControl() => this.InitializeComponent();

    // Allow adding with the Enter key as well
    private void InputTextBox_KeyDown(object sender,
        Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
            AddCommand?.Execute(null);
    }
}
