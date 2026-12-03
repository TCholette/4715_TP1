using System.Collections;
using UnityEngine;

public class ZoomOutHandler : MonoBehaviour
{
    public static Coroutine currentInstance;

    private static ZoomOutHandler Instance;

    private void Awake()
    {
        Instance = this;
    }

    public static void StartZoom(float zoomOutTime, float targetZoom)
    {
        if (currentInstance != null)
        {
            Instance.StopCoroutine(currentInstance);
        }
        currentInstance = Instance.StartCoroutine(ZoomOut(zoomOutTime, targetZoom));
    }

    private static IEnumerator ZoomOut(float zoomOutTime, float targetZoom)
    {
        Camera[] childs = Camera.main.GetComponentsInChildren<Camera>();

        float time = 0;
        float fov = Camera.main.fieldOfView;

        while (time < zoomOutTime)
        {
            foreach (Camera cam in childs)
            {
                cam.fieldOfView = Mathf.LerpAngle(fov, targetZoom, time / zoomOutTime);
            }
            time += Time.deltaTime;
            yield return null;
        }
        foreach (Camera cam in childs)
        {
            cam.fieldOfView = targetZoom;
        }
        currentInstance = null;
    }
}
