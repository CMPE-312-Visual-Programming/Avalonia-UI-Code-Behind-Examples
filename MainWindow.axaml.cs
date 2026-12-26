using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Avalonia_UI_Code_Behind_Examples;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnSelected(object? sender, RoutedEventArgs e)
    {
        if (sender is RadioButton radioButton && radioButton.IsChecked == true)
        {
            SelectionText.Text = radioButton?.Content?.ToString() + " is " + radioButton?.IsChecked.ToString();
        }
    }
}