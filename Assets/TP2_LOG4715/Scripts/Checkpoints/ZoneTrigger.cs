using System.Collections;
using UnityEngine;

public class ZoneTrigger : MonoBehaviour
{
    [SerializeField] private Sprite sprite;
    [SerializeField] private Zone myZone;

    [Header("Animation")]
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float stayDuration = 2f;
    [SerializeField] private float fadeOutDuration = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (ZoneManager.MaZoneTrigger(myZone))
            {
                Collide();
            }
        }
    }

    private void Collide()
    {
        UiFader.Instance.FadePicture(0f, 0f, after: () =>
        {
            UiFader.Instance.FadePicture(fadeInDuration, 1f, sprite, 5, 2, stayDuration, () =>
            {
                UiFader.Instance.FadePicture(fadeOutDuration, 0f);
            });
        });
    }
}
