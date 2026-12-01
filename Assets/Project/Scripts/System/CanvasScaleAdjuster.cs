using UnityEngine;
using UnityEngine.UI;

public class CanvasScaleAdjuster : MonoBehaviour
{
    CanvasScaler canvasScaler;
    int lastScreenWidth;
    int lastScreenHeight;

    void Awake()
    {
        canvasScaler = GetComponent<CanvasScaler>();

        AdjustScale();
    }

    void Update()
    {
        if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
        {
            AdjustScale();
        }
    }

    void AdjustScale()
    {
        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;

        float targetAspect = canvasScaler.referenceResolution.x / canvasScaler.referenceResolution.y;
        float currentAspect = (float)Screen.width / Screen.height;

        canvasScaler.matchWidthOrHeight = currentAspect > targetAspect ? 1f : 0f;
    }
}
