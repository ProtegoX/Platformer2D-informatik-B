using UnityEngine;

public class CameraAspect : MonoBehaviour
{
    [SerializeField] private float targetWidth = 845f;
    [SerializeField] private float targetHeight = 369f;

    void Start()
    {
        float targetAspect = targetWidth / targetHeight;
        float windowAspect = (float)Screen.width / Screen.height;
        float scaleWidth = targetAspect / windowAspect;
        Camera cam = GetComponent<Camera>();

        if (scaleWidth < 1.0f)
        {
            Rect rect = cam.rect;
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;
            cam.rect = rect;
        }
        else
        {
            float scaleHeight = 1.0f / scaleWidth;
            Rect rect = cam.rect;
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;
            cam.rect = rect;
        }
    }
}