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
        _ = StartStepCountingAsync();

    }

    private async Task StartStepCountingAsync()
    {
        if (_stepCounterService.IsSupported)
        {
            var started = await _stepCounterService.StartCountingAsync();
            if (!started)
            {
                StepCountLabel.Text = "Step counter service is not available.";
            }
        }
        else
        {
            StepCountLabel.Text = "Step counter service is not available on this device.";
        }
    }

    private void OnStepCountChanged(object? sender, int stepCount)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            StepCountLabel.Text = $"Steps: {stepCount}";
        });
    }
}