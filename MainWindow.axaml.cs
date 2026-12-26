using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Avalonia_UI_Code_Behind_Examples;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnClick(object? sender, RoutedEventArgs e)
    {
        MyDisplayedText.Text = MyInputBox.Text;
    }
}