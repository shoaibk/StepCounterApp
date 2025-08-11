using StepCounterApp.Services;

namespace StepCounterApp;

public partial class MainPage : ContentPage
{
    private readonly IStepCounterService _stepCounterService;

    public MainPage(IStepCounterService stepCounterService)
    {
        InitializeComponent();
        _stepCounterService = stepCounterService;

        // Subscribe to step updates
        MessagingCenter.Subscribe<object, int>(this, "StepUpdated", OnStepUpdated);
    }

    private void OnStepUpdated(object sender, int stepCount)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            StepCountLabel.Text = $"Steps: {stepCount}";
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            if (!_stepCounterService.IsCountingSteps)
            {
                await _stepCounterService.StartCountingAsync();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();

        // Unsubscribe from messaging center
        MessagingCenter.Unsubscribe<object>(this, "StepUpdated");

        if (_stepCounterService.IsCountingSteps)
        {
            await _stepCounterService.StopCountingAsync();
        }
    }
}