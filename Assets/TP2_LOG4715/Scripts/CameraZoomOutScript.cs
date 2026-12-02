using System.Collections;
using UnityEngine;

public class CameraZoomOutScript : MonoBehaviour
{
    public float zoomOutTime = 2;
    public float targetZoom = 120;
    private bool _isStarted = false;

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            StartCoroutine(ZoomOut());
        }
    }

    private IEnumerator ZoomOut() {
        if (!_isStarted) {
            _isStarted = true;
            float time = 0;
            float fov = Camera.main.fieldOfView;
            while (time < zoomOutTime) {
                Camera.main.fieldOfView = Mathf.LerpAngle(fov, targetZoom, time / zoomOutTime);
                time += Time.deltaTime;
                yield return null;
            }
            Camera.main.fieldOfView = targetZoom;
        }
    }

}
