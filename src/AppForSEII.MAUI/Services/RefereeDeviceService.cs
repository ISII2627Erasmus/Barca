namespace AppForSEII.MAUI.Services;

// Wraps the MAUI device APIs used by Referee Mode. Every call is safe on devices without the feature
// (Windows has no vibration motor, so there the page only shows the visual flash).
public class RefereeDeviceService
{
    public bool CanVibrate
    {
        get
        {
            try { return Vibration.Default.IsSupported; }
            catch (Exception) { return false; }
        }
    }

    public void EnterMatchMode()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            // The screen must not turn off while the referee watches the game.
            DeviceDisplay.Current.KeepScreenOn = true;
#if ANDROID
            if (Platform.CurrentActivity is { } activity)
                activity.RequestedOrientation = Android.Content.PM.ScreenOrientation.SensorLandscape;
#endif
        });
    }

    public void LeaveMatchMode()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            DeviceDisplay.Current.KeepScreenOn = false;
#if ANDROID
            if (Platform.CurrentActivity is { } activity)
                activity.RequestedOrientation = Android.Content.PM.ScreenOrientation.Unspecified;
#endif
        });
    }

    // One short pulse: a point was added.
    public void ScorePulse()
    {
        Haptic(HapticFeedbackType.Click);
        Vibrate(60);
    }

    // Two short pulses: a different pattern, so Undo can be felt without looking.
    public async Task UndoPulseAsync()
    {
        Vibrate(40);
        await Task.Delay(120);
        Vibrate(40);
    }

    // Long pulse: the match has ended.
    public void EndPulse()
    {
        Haptic(HapticFeedbackType.LongPress);
        Vibrate(300);
    }

    private static void Haptic(HapticFeedbackType type)
    {
        try
        {
            if (HapticFeedback.Default.IsSupported)
                HapticFeedback.Default.Perform(type);
        }
        catch (Exception ex) when (ex is FeatureNotSupportedException or PermissionException)
        {
        }
    }

    private void Vibrate(int milliseconds)
    {
        try
        {
            if (CanVibrate)
                Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(milliseconds));
        }
        catch (Exception ex) when (ex is FeatureNotSupportedException or PermissionException)
        {
        }
    }
}