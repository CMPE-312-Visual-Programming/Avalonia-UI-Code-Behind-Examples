using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Avalonia_UI_Code_Behind_Examples;

public partial class MainWindow : Window
{
    private int _value = 0;
    public MainWindow()
    {
        InitializeComponent();
        MyText.Text = _value.ToString();
    }

    private void OnClick(object? sender, RoutedEventArgs e)
    {
        _value++;
        MyText.Text = _value.ToString();
    }
}