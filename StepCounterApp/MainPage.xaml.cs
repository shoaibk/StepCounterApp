using StepCounterApp.Services;

namespace StepCounterApp;

public partial class MainPage : ContentPage
{
    private readonly IStepCounterService _stepCounterService;

    public MainPage(IStepCounterService stepCounterService)
    {
        InitializeComponent();
        _stepCounterService = stepCounterService;
        
        _stepCounterService.StepCountChanged += OnStepCountChanged;
        
        StartStepCounting();
    }

    private void OnStepCountChanged(object? sender, int stepCount)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            StepCountLabel.Text = $"Steps: {stepCount}";
        });
    }

    private async void StartStepCounting()
    {
        await _stepCounterService.StartCountingAsync();
    }
}