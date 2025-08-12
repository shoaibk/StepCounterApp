using StepCounterApp.Services;

namespace StepCounterApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new AppShell();
    }
}