using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UiFader : MonoBehaviour
{
    public static UiFader Instance;
    [SerializeField] private SpriteRenderer _worldObj;
    [SerializeField] private Image _darkScreen;
    [SerializeField] private float _steps;
    [SerializeField] private float _seconds;
    [SerializeField] private Sprite _noSprite;
    [SerializeField] private Image _picture;
    [SerializeField] private TextMeshProUGUI _text;

    private Coroutine worldDarkRoutine;
    private Coroutine uiDarkRoutine;
    private Coroutine pictureRoutine;
    private Coroutine textRoutine;

    private void Awake()
    {
        _darkScreen.color = new Color(_darkScreen.color.r, _darkScreen.color.g, _darkScreen.color.b, 1f);
        Instance = this;
        FadeDarkscreen(2f, 0f);
    }

    public void FadeWorldDark(float duration, float endA, float stayDuration = 0, Action after = null)
    {
        if (worldDarkRoutine != null)
        {
            StopCoroutine(worldDarkRoutine);
        }
        worldDarkRoutine = StartCoroutine(FadeRoutine(_worldObj.gameObject, endA, duration, stayDuration, after));
    }
    public void FadeDarkscreen(float duration, float endA, float stayDuration = 0, Action after = null)
    {
        if (uiDarkRoutine != null)
        {
            StopCoroutine(uiDarkRoutine);
        }
        uiDarkRoutine = StartCoroutine(FadeRoutine(_darkScreen.gameObject, endA, duration, stayDuration, after));
    }
    public void FadePicture(float duration, float endA, Sprite sprite = null, float xScale = 1, float yScale = 1, float stayDuration = 0, Action after = null)
    {
        if (pictureRoutine != null)
        {
            StopCoroutine(pictureRoutine);
        }
        if (sprite != null)
        {
            _picture.rectTransform.localScale = new Vector3(xScale, yScale, 1f);
            _picture.sprite = sprite;
        }
        pictureRoutine = StartCoroutine(FadeRoutine(_picture.gameObject, endA, duration, stayDuration, after));
    }
    public void FadeText(float duration, float endA, string text = null, float stayDuration =0, Action after = null)
    {
        if (textRoutine != null)
        {
            StopCoroutine(textRoutine);
        }
        if (text != null)
        {
            _text.text = text;
        }
        textRoutine = StartCoroutine(FadeRoutine(_text.gameObject, endA, duration, stayDuration, after));
    }
    private IEnumerator FadeRoutine(GameObject target, float endAlpha, float duration, float stayDuration, Action after)
    {
        Image image = target.GetComponent<Image>();
        TextMeshProUGUI text = target.GetComponent<TextMeshProUGUI>();
        SpriteRenderer spriteRend = target.GetComponent<SpriteRenderer>();

        float startAlpha = 0f;
        Color color = Color.white;
        if (image != null)
        {
            startAlpha = image.color.a;
            color = image.color;
        }
        if (text != null)
        {
            startAlpha = text.color.a;
            color = text.color;
        }
        if (spriteRend != null)
        {
            startAlpha = spriteRend.color.a;
            color = spriteRend.color;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);

            color.a = alpha; 
            if (image != null)
            {
                image.color = color;
            }
            if (text != null)
            {
                text.color = color;
            }
            if (spriteRend != null)
            {
                spriteRend.color = color;
            }
            yield return null;
        }

        color.a = endAlpha;
        if (image != null)
        {
            image.color = color;
        }
        if (text != null)
        {
            text.color = color;
        }
        if (spriteRend != null)
        {
            spriteRend.color = color;
        }

        yield return new WaitForSeconds(stayDuration);

        after?.Invoke();
    }
}
