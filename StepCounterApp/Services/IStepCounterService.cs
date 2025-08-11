using System;

namespace StepCounterApp.Services;

public interface IStepCounterService
{
    Task StartCountingAsync();
    Task StopCountingAsync();
    bool IsCountingSteps { get; }
}
