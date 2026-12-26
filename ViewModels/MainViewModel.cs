using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia_UI_Code_Behind_Examples.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";
}