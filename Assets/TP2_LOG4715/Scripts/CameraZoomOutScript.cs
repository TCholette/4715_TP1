using System.Collections;
using UnityEngine;

public class CameraZoomOutScript : MonoBehaviour
{
    public float zoomOutTime = 2;
    public float targetZoom = 120;
    private bool _isStarted = false;



    private void OnTriggerStay2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (!_isStarted)
            {
                _isStarted = true;
                ZoomOutHandler.StartZoom(zoomOutTime, targetZoom);
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _isStarted = false;
        }
    }


}
