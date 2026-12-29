
using UnityEngine;

public class AndroidHapticsService : IHapticsService
{
    public void Vibrate(long milliseconds)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass unityPlayer =
                new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                using (AndroidJavaObject activity =
                    unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                {
                    using (AndroidJavaObject vibrator =
                        activity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
                    {
                        using (AndroidJavaClass vibrationEffect =
                            new AndroidJavaClass("android.os.VibrationEffect"))
                        {
                            AndroidJavaObject effect =
                                vibrationEffect.CallStatic<AndroidJavaObject>(
                                    "createOneShot",
                                    milliseconds,
                                     DEFAULT_AMPLITUDE
                                );

                            vibrator.Call("vibrate", effect);

                            effect.Dispose();
                        }
                    }
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Haptics failed: " + e.Message);
        }
#endif
    }

    private const int DEFAULT_AMPLITUDE = -1;
}
