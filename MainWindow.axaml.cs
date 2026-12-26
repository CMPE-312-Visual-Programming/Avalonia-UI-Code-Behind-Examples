using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Avalonia_UI_Code_Behind_Examples;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        CheckControl.Content = CheckControl.IsChecked==true?"True":"False";
    }

    private void OnIsCheckedChange(object? sender, RoutedEventArgs e)
    {
        CheckControl.Content = CheckControl.IsChecked==true?"True":"False";
    }
}