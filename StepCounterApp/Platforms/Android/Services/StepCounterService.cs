using Android.Content;
using Android.Hardware;
using StepCounterApp.Services;
using IServiceProvider = System.IServiceProvider;

namespace StepCounterApp.Platforms.Android.Services;

public class StepCounterService : Java.Lang.Object, IStepCounterService, ISensorEventListener
{
    private readonly SensorManager _sensorManager;
    private readonly Sensor _stepCounter;
    private bool _isCountingSteps;
    private int _initialSteps = -1;

    public bool IsCountingSteps => _isCountingSteps;

    public StepCounterService()
    {
        _sensorManager = Platform.AppContext.GetSystemService(Context.SensorService) as SensorManager ?? throw new InvalidOperationException("SensorManager not available");
        _stepCounter = _sensorManager.GetDefaultSensor(SensorType.StepCounter);
    }

    public Task StartCountingAsync()
    {
        if (_stepCounter == null)
        {
            throw new Exception("Step counter sensor not available on this device");
        }

        _isCountingSteps = true;
        _sensorManager.RegisterListener(this, _stepCounter, SensorDelay.Normal);
        return Task.CompletedTask;
    }

    public Task StopCountingAsync()
    {
        _isCountingSteps = false;
        _sensorManager.UnregisterListener(this);
        return Task.CompletedTask;
    }

    public void OnAccuracyChanged(Sensor? sensor, SensorStatus accuracy)
    {
        // Not used but required by interface
    }

    public void OnSensorChanged(SensorEvent? e)
    {
        if (e?.Sensor?.Type != SensorType.StepCounter) return;

        var steps = (int)e.Values[0];
        
        if (_initialSteps == -1)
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
}
