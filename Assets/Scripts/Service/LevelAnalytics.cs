using UnityEngine;

// Preserve the existing component and UnityEvent binding without synthetic results.
public class LevelAnalytics : MonoBehaviour
{
    public void CompleteLevel()
    {
        if (Services.Save != null)
            Services.Analytics?.Track("level_completed", Services.Save.GetInt("Level", 1));
    }
}
