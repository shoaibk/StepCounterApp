using CoreMotion;
using Foundation;
using StepCounterApp.Services;

namespace StepCounterApp.Platforms.iOS
{
    public class StepCounterService : IStepCounterService
    {
        private CMPedometer? _pedometer;
        private bool _isCountingSteps;

        public event EventHandler<int>? StepCountChanged;

        public bool IsSupported => CMPedometer.IsStepCountingAvailable;

        public async Task<bool> StartCountingAsync()
        {
            if (!IsSupported)
                return false;

            if (_isCountingSteps)
                return true;

            _pedometer = new CMPedometer();

            try
            {
                var startDate = NSDate.Now;
                
                _pedometer.StartPedometerUpdates(startDate, (data, error) =>
                {
                    if (error == null && data != null)
                    {
                        var stepCount = data.NumberOfSteps?.Int32Value ?? 0;
                        
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            StepCountChanged?.Invoke(this, stepCount);
                        });
                    }
                    else if (error != null)
                    {
                        Console.WriteLine($"Pedometer error: {error.LocalizedDescription}");
                    }
                });

                _isCountingSteps = true;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting step counting: {ex.Message}");
                return false;
            }
        }

        public async Task StopCountingAsync()
        {
            if (_pedometer != null && _isCountingSteps)
            {
                _pedometer.StopPedometerUpdates();
                _isCountingSteps = false;
            }
        }

        public async Task<int> GetStepCountAsync()
        {
            if (!IsSupported || _pedometer == null)
                return 0;

            var tcs = new TaskCompletionSource<int>();
            
            var startDate = NSDate.FromTimeIntervalSinceNow(-86400); // 24 hours ago
            var endDate = NSDate.Now;

            _pedometer.QueryPedometerData(startDate, endDate, (data, error) =>
            {
                if (error == null && data != null)
                {
                    var stepCount = data.NumberOfSteps?.Int32Value ?? 0;
                    tcs.SetResult(stepCount);
                }
                else
                {
                    tcs.SetResult(0);
                }
            });

            return await tcs.Task;
        }
    }
}