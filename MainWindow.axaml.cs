using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Avalonia_UI_Code_Behind_Examples;

public partial class MainWindow : Window
{
    private ObservableCollection<string> _comboItems;
    private ObservableCollection<string> _listItems;

    public MainWindow()
    {
        InitializeComponent();

        _comboItems = new ObservableCollection<string>()
        {
            "First Item",
            "Second Item",
            "Third Item"
        };

        _listItems = new ObservableCollection<string>();

        MyComboBox.ItemsSource = _comboItems;
        MyComboBox.SelectedIndex = 0;
        MyList.ItemsSource = _listItems;
    }

    private void OnAssign(object? sender, RoutedEventArgs e)
    {
        if (MyComboBox.SelectedIndex == -1)
            return;

        _listItems.Add(_comboItems[MyComboBox.SelectedIndex]);
    }
}