using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Windows.Input;

namespace TodoApp.Controls;

public sealed partial class TodoInputControl : UserControl
{
    // プレースホルダー
    public static readonly DependencyProperty PlaceholderTextProperty =
        DependencyProperty.Register(nameof(PlaceholderText), typeof(string),
            typeof(TodoInputControl), new PropertyMetadata("タスクを入力..."));
    public string PlaceholderText
    {
        get => (string)GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    // 入力テキスト
    public static readonly DependencyProperty InputTextProperty =
        DependencyProperty.Register(nameof(InputText), typeof(string),
            typeof(TodoInputControl), new PropertyMetadata(string.Empty));
    public string InputText
    {
        get => (string)GetValue(InputTextProperty);
        set => SetValue(InputTextProperty, value);
    }

    // 追加ボタンのコマンド
    public static readonly DependencyProperty AddCommandProperty =
        DependencyProperty.Register(nameof(AddCommand), typeof(ICommand),
            typeof(TodoInputControl), new PropertyMetadata(null));
    public ICommand? AddCommand
    {
        get => (ICommand?)GetValue(AddCommandProperty);
        set => SetValue(AddCommandProperty, value);
    }

    // コンストラクタ
    public TodoInputControl() => this.InitializeComponent();

    // Enter キーでも追加できるようにする
    private void InputTextBox_KeyDown(object sender,
        Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
            AddCommand?.Execute(null);
    }
}
