using System.Collections;
using UnityEngine;

public class ZoneTrigger : MonoBehaviour
{
    [SerializeField] private Sprite sprite;
    [SerializeField] private Zone myZone;
    //[SerializeField] private SpriteRenderer spriteRenderer;
    //[SerializeField] private SpriteRenderer spriteRenderer2;

    [Header("Animation")]
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float stayDuration = 2f;
    [SerializeField] private float fadeOutDuration = 1f;

    //[SerializeField] Vector3 offset = new Vector3(4, 4, 0);
    //private float durationUpdateTransform;

    private Coroutine fadeCoroutine;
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

    //private IEnumerator AfficherImage()
    //{
    //    spriteRenderer.gameObject.SetActive(true);

    //    // Fade In
    //    yield return StartCoroutine(Fade(0f, 1f, fadeInDuration));

    //    // Stay
    //    yield return new WaitForSeconds(stayDuration);

    //    // Fade Out
    //    yield return StartCoroutine(Fade(1f, 0f, fadeOutDuration));

    //    spriteRenderer.gameObject.SetActive(false);

    //    fadeCoroutine = null;
    //}

    //private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    //{
    //    float elapsed = 0f;

    //    Color color = spriteRenderer.color;
    //    while (elapsed < duration)
    //    {
    //        elapsed += Time.deltaTime;

    //        float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);

    //        color.a = alpha;
    //        spriteRenderer.color = color;
    //        spriteRenderer2.color = color;

    //        yield return null;
    //    }

    //    color.a = endAlpha;
    //    spriteRenderer.color = color;
    //}

    //private IEnumerator Transform(GameObject collidedGameObj)
    //{
    //    float elapsed = 0f;
    //    spriteRenderer.transform.position = (collidedGameObj.transform.position + offset);
    //    while (elapsed < durationUpdateTransform)
    //    {
    //        elapsed += Time.deltaTime;
    //        //spriteRenderer.transform.position = (collidedGameObj.transform.position + offset);
    //        yield return null;
    //    }
    //}
}
