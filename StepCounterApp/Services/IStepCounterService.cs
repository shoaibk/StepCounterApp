namespace StepCounterApp.Services
{
    public interface IStepCounterService
    {
        event EventHandler<int> StepCountChanged;
        Task<bool> StartCountingAsync();
        Task StopCountingAsync();
        Task<int> GetStepCountAsync();
        bool IsSupported { get; }
    }
}