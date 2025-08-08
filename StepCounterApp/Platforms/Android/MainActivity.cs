using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Hardware;
using Android.Content;
using Android.Runtime;
using AndroidX.Core.App;

namespace StepCounterApp;

[Activity(
    Theme = "@style/Maui.SplashTheme", 
    Label = "StepCounterApp", 
    MainLauncher = true, 
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode)]
public class MainActivity : MauiAppCompatActivity, ISensorEventListener
{
    SensorManager? sensorManager;
    Sensor? stepSensor;
    bool isEmulator = false;
    int simulatedSteps = 0;
    System.Timers.Timer? simulatorTimer;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        try
        {
            // Detect if running on emulator
            isEmulator = IsEmulator();

            sensorManager = (SensorManager?)GetSystemService(SensorService);
            stepSensor = sensorManager?.GetDefaultSensor(SensorType.StepCounter);

            // If emulator or no sensor available, start simulator mode
            if (isEmulator || stepSensor == null)
            {
                StartSimulatorMode();
                return;
            }

            // Request permissions for Android 10+
            if (Build.VERSION.SdkInt >= BuildVersionCodes.Q)
            {
                if (CheckSelfPermission(Android.Manifest.Permission.ActivityRecognition) != Permission.Granted)
                {
                    RequestPermissions(new string[] { Android.Manifest.Permission.ActivityRecognition }, 1001);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"MainActivity OnCreate error: {ex.Message}");
            // Start simulator mode on error
            StartSimulatorMode();
        }
    }

    private bool IsEmulator()
    {
        return Build.Product?.Contains("sdk") == true ||
               Build.Model?.Contains("Emulator") == true ||
               Build.Model?.Contains("Android SDK") == true ||
               Build.Manufacturer?.Contains("Genymotion") == true ||
               Build.Hardware?.Contains("goldfish") == true ||
               Build.Hardware?.Contains("ranchu") == true;
    }

    private void StartSimulatorMode()
    {
        System.Diagnostics.Debug.WriteLine("Starting simulator mode for step counting");
        
        // In emulator, increment steps every 3 seconds for demo
        simulatorTimer = new System.Timers.Timer(3000);
        simulatorTimer.Elapsed += (sender, e) =>
        {
            simulatedSteps++;
            MainThread.BeginInvokeOnMainThread(() =>
            {
                MessagingCenter.Send<object, int>(this, "StepUpdated", simulatedSteps);
            });
        };
        simulatorTimer.Start();

        // Send initial value immediately
        MainThread.BeginInvokeOnMainThread(() =>
        {
            MessagingCenter.Send<object, int>(this, "StepUpdated", 0);
        });
    }

    protected override void OnResume()
    {
        base.OnResume();
        
        try
        {
            if (!isEmulator && stepSensor != null && sensorManager != null)
            {
                sensorManager.RegisterListener(this, stepSensor, SensorDelay.Ui);
                System.Diagnostics.Debug.WriteLine("Step sensor registered");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"OnResume error: {ex.Message}");
        }
    }

    protected override void OnPause()
    {
        base.OnPause();
        
        try
        {
            if (!isEmulator && sensorManager != null)
            {
                sensorManager.UnregisterListener(this);
                System.Diagnostics.Debug.WriteLine("Step sensor unregistered");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"OnPause error: {ex.Message}");
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        try
        {
            simulatorTimer?.Stop();
            simulatorTimer?.Dispose();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"OnDestroy error: {ex.Message}");
        }
    }

    public void OnAccuracyChanged(Sensor? sensor, [GeneratedEnum] SensorStatus accuracy) 
    {
        // Called when sensor accuracy changes, not needed for step counting
    }

    public void OnSensorChanged(SensorEvent? e)
    {
        try
        {
            if (e?.Sensor?.Type == SensorType.StepCounter && e.Values?.Count > 0)
            {
                var totalSteps = (int)e.Values[0];
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    MessagingCenter.Send<object, int>(this, "StepUpdated", totalSteps);
                });
                System.Diagnostics.Debug.WriteLine($"Step count updated: {totalSteps}");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"OnSensorChanged error: {ex.Message}");
        }
    }
}