using CoreMotion;
using Foundation;
using StepCounterApp.Services;

namespace StepCounterApp.Platforms.iOS.Services;

public sealed class IOStepCounterService : IStepCounterService
    {
        public event EventHandler<int>? StepCountChanged;

        private CMPedometer? _pedometer;
        private bool _isListening;
        private int _currStepCount;

        public Task<bool> RequestPermissionAsync()
        {
            if (!CMPedometer.IsStepCountingAvailable)
                return Task.FromResult(false);

            var status = CMPedometer.AuthorizationStatus;
            if (status == CMAuthorizationStatus.Denied || status == CMAuthorizationStatus.Restricted)
                return Task.FromResult(false);

            return Task.FromResult(true);
        }

        public Task StartCountingAsync()
        {
            if (_isListening) return Task.CompletedTask;

            if (!CMPedometer.IsStepCountingAvailable)
                throw new NotSupportedException("This device doesn’t support step counting.");

            _pedometer ??= new CMPedometer();
            _pedometer.StartPedometerUpdates(NSDate.Now, (data, error) =>
            {
                if (error is not null) {
                    Console.WriteLine($"IOStepCounterService Err: {error.LocalizedDescription}");
                    return;
                }

                if (data is null) return;

                var steps = (int)data.NumberOfSteps;
                if (steps == _currStepCount) return;

                _currStepCount = steps;
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    StepCountChanged?.Invoke(this, _currStepCount);
                });
            });

            _isListening = true;
            return Task.CompletedTask;
        }

        public Task StopCountingAsync()
        {
            if (!_isListening) return Task.CompletedTask;

            _pedometer?.StopPedometerUpdates();
            _isListening = false;
            return Task.CompletedTask;
        }

        public int GetCurrStepCount() => _currStepCount;
    }
