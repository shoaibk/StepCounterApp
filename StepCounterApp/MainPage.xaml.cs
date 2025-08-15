namespace StepCounterApp;


public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        MessagingCenter.Subscribe<object, int>(this, "StepUpdated", (_, totalSinceBoot) =>
        {
            StepCountLabel.Text = $"Steps: {totalSinceBoot}";
        });

        MessagingCenter.Subscribe<object, string>(this, "StepError", (_, message) =>
        {
            StepCountLabel.Text = message;
        });
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        MessagingCenter.Unsubscribe<object, int>(this, "StepUpdated");
        MessagingCenter.Unsubscribe<object, string>(this, "StepError");
    }
}
