using CoreMotion;
using Foundation;
using StepCounterApp.Services;

namespace StepCounterApp.Platforms.iOS.Services;

public class StepCounterService : IStepCounterService
{
    private readonly CMPedometer _pedometer;
    private bool _isCountingSteps;
    private int _initialSteps;
    private NSOperationQueue _mainQueue;

    public bool IsCountingSteps => _isCountingSteps;

    public StepCounterService()
    {
        _pedometer = new CMPedometer();
        _mainQueue = NSOperationQueue.MainQueue;
    }

    public async Task StartCountingAsync()
    {
        if (!CMPedometer.IsStepCountingAvailable)
        {
            throw new Exception("Step counting is not available on this device");
        }

        _isCountingSteps = true;
        var now = NSDate.Now;
        
        _pedometer.StartPedometerUpdates(now, (data, error) =>
        {
            if (error != null)
            {
                System.Diagnostics.Debug.WriteLine($"Pedometer error: {error.LocalizedDescription}");
                return;
            }

            if (data != null)
            {
                var steps = (int)data.NumberOfSteps;
                if (_initialSteps == 0)
                {
                    _initialSteps = steps;
                    return;
                }

                var currentSteps = steps - _initialSteps;
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    MessagingCenter.Send<object, int>(this, "StepUpdated", currentSteps);
                });
            }
        });
    }

    public Task StopCountingAsync()
    {
        _isCountingSteps = false;
        _pedometer.StopPedometerUpdates();
        return Task.CompletedTask;
    }
}
