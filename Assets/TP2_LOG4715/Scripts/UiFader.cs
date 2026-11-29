using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UiFader : MonoBehaviour
{
    public static UiFader Instance;
    [SerializeField] private Image _image;
    [SerializeField] private float _speed;
    private void Awake()
    {
        Instance = this;
        Deactivate(null);
    }

    public void Activate(Action after)
    {
        StartCoroutine(FadeToAlpha(1, after));
    }

    public void Deactivate(Action after)
    {
        StartCoroutine(FadeToAlpha(0, after));
    }

    private IEnumerator FadeToAlpha(float alpha, Action after)
    {
        float tolerance = 0.01f;
        int i = 0;
        float baseAlpha = _image.color.a;
        while (Mathf.Abs(_image.color.a - alpha) > tolerance) {
            _image.color = new Color(_image.color.r, _image.color.g, _image.color.b, Mathf.Lerp(baseAlpha, alpha, i * Time.fixedDeltaTime/_speed));
            i++;
            yield return null;
        }
        after?.Invoke();
    }
}
