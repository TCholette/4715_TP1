using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UiFader : MonoBehaviour
{
    public static UiFader Instance;
    [SerializeField] private Image _image;
    [SerializeField] private float _steps;
    [SerializeField] private float _seconds;

    private float baseAlpha = 0;

    private void Awake()
    {
        Instance = this;
        Deactivate(null);
    }

    public void SetBaseAlpha(float baseA, Action after = null)
    {
        if (baseAlpha != baseA)
        {
            baseAlpha = baseA;
            Deactivate();
        }
    }

    public void Activate(Action after = null)
    {
        StartCoroutine(FadeToAlpha(1, after));
    }

    public void Deactivate(Action after = null)
    {
        StartCoroutine(FadeToAlpha(baseAlpha, after));
    }

    private IEnumerator FadeToAlpha(float alpha, Action after = null)
    {
        float tolerance = 0.01f;
        int i = 0;
        float oldAlpha = _image.color.a;
        while (Mathf.Abs(_image.color.a - alpha) > tolerance) {
            _image.color = new Color(_image.color.r, _image.color.g, _image.color.b, Mathf.Lerp(oldAlpha, alpha, i /_steps));
            i++;
            yield return new WaitForSeconds(_seconds/_steps);
        }
        after?.Invoke();
    }
}
