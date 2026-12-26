using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Avalonia_UI_Code_Behind_Examples;

public enum States
{
    TRUE,
    FALSE,
    WAITING
}

public partial class MainWindow : Window
{
    private States _state = States.FALSE;
    public MainWindow()
    {
        InitializeComponent();
        ChangeState();

    }

    private void OnCheckedChange(object? sender, RoutedEventArgs e)
    {
        ChangeState();
    }
    
    private void ChangeState()
    {
        switch (MyCheckBox.IsChecked)
        {
            case true:
                _state = States.TRUE;
                break;
            case false:
                _state = States.FALSE;
                break;
            default:
                _state = States.WAITING;
                break;
        }
        MyCheckBox.Content = _state.ToString();
    }
}