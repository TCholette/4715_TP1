using System;
using System.Collections;
using UnityEngine;
using UnityEngine.LightTransport;
using UnityEngine.UI;

public class UiFader : MonoBehaviour
{
    public static UiFader Instance;
    [SerializeField] private SpriteRenderer _worldObj;
    [SerializeField] private Image _image;
    [SerializeField] private float _steps;
    [SerializeField] private float _seconds;

    private void Awake()
    {
        _image.color = new Color(_image.color.r, _image.color.g, _image.color.b, 0);
        Instance = this;
        StartCoroutine(FadeToAlpha(0, false));
    }

    public void SetBaseAlpha(float value, bool isWorld = false, Action after = null)
    {
        StartCoroutine(FadeToAlpha(value, isWorld, after));
    }

    private IEnumerator FadeToAlpha(float alpha, bool isWorld, Action after = null)
    {
        float tolerance = 0.01f;
        int i = 0;
        if (isWorld)
        {
            while (Mathf.Abs(_worldObj.color.a - alpha) > tolerance)
            {
                float oldAlpha = _worldObj.color.a;
                _worldObj.color = new Color(_image.color.r, _image.color.g, _image.color.b, Mathf.Lerp(oldAlpha, alpha, i / _steps));
                i++;
                yield return new WaitForSeconds(_seconds / _steps);
            }
        }
        else
        {
            while (Mathf.Abs(_image.color.a - alpha) > tolerance)
            {
                float oldAlpha = _image.color.a;
                _image.color = new Color(_image.color.r, _image.color.g, _image.color.b, Mathf.Lerp(oldAlpha, alpha, i / _steps));
                i++;
                yield return new WaitForSeconds(_seconds / _steps);
            }
        }
        after?.Invoke();
    }
}
