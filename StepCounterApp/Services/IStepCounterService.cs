namespace StepCounterApp.Services;

public interface IStepCounterService
{
    event EventHandler<int> StepCountChanged;
    Task<bool> RequestPermissionAsync();
    Task StartCountingAsync();
    Task StopCountingAsync();
    int GetCurrStepCount();
}
