using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UiFader : MonoBehaviour
{
    public static UiFader Instance;
    [SerializeField] private SpriteRenderer _worldObj;
    [SerializeField] private Image _image;
    [SerializeField] private float _steps;
    [SerializeField] private float _seconds;

    private float baseAlpha = 0;

    private void Awake()
    {
        _image.color = new Color(_image.color.r, _image.color.g, _image.color.b, 0);
        Instance = this;
        Deactivate();
    }

    public void SetBaseAlpha(float baseA, bool isWorld = false, Action after = null)
    {
        if (baseAlpha != baseA)
        {
            baseAlpha = baseA;
            Deactivate(isWorld);
        }
    }

    public void Activate(bool isWorld = false, Action after = null)
    {
        StartCoroutine(FadeToAlpha(1, isWorld, after));
    }

    public void Deactivate(bool isWorld = false, Action after = null)
    {
        StartCoroutine(FadeToAlpha(baseAlpha, isWorld, after));
    }

    private IEnumerator FadeToAlpha(float alpha, bool isWorld, Action after = null)
    {
        float tolerance = 0.01f;
        int i = 0;
        float oldAlpha = _image.color.a;
        while (Mathf.Abs(_image.color.a - alpha) > tolerance) {
            if (isWorld)
            {
                _worldObj.color = new Color(_image.color.r, _image.color.g, _image.color.b, Mathf.Lerp(oldAlpha, alpha, i / _steps));
            }
            else
            {
                _image.color = new Color(_image.color.r, _image.color.g, _image.color.b, Mathf.Lerp(oldAlpha, alpha, i / _steps));
            }
            i++;
            yield return new WaitForSeconds(_seconds/_steps);
        }
        after?.Invoke();
    }
}
