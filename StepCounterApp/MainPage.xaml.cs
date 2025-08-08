namespace StepCounterApp;

public partial class MainPage : ContentPage
{
    private int initialStepCount = -1;
    private bool isFirstUpdate = true;

    public MainPage()
    {
        InitializeComponent();
        MessagingCenter.Subscribe<object, int>(this, "StepUpdated", (sender, totalSteps) =>
        {
            // Record baseline value on first step count received
            if (initialStepCount == -1)
            {
                initialStepCount = totalSteps;
                
                // Update status display
                if (isFirstUpdate)
                {
                    StatusLabel.Text = totalSteps == 0 ? "Emulator Mode - Demo Steps" : "Real Device - Step Sensor Active";
                    isFirstUpdate = false;
                }
            }
            
            // Calculate steps since app started
            int currentSessionSteps = totalSteps - initialStepCount;
            StepCountLabel.Text = $"Steps: {currentSessionSteps}";
        });
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        MessagingCenter.Unsubscribe<object, int>(this, "StepUpdated");
    }
}