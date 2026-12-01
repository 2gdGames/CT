using System;
using DG.Tweening;
using UnityEngine;

[Serializable]
public class TweenSettings
{
    public TweenType tweenType = TweenType.Scale;
    public float duration = 0.2f;
    public Ease easeType = Ease.OutBack;
    public Vector3 startValue = Vector3.zero;
    public Vector3 endValue = Vector3.one;
}

public class TweenComponent : MonoBehaviour
{
    [SerializeField] TweenSettings[] tweenSettings;

    RectTransform rectTransform;
    CanvasGroup canvasGroup;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public float GetDuration()
    {
        return tweenSettings[0].duration;
    }

    public void ResetToStart()
    {
        for (int i = 0; i < tweenSettings.Length; i++)
        {
            SetValue(tweenSettings[i].tweenType, tweenSettings[i].startValue);
        }
    }

    public void ResetToEnd()
    {
        for (int i = 0; i < tweenSettings.Length; i++)
        {
            SetValue(tweenSettings[i].tweenType, tweenSettings[i].endValue);
        }
    }

    public void PlayTweens()
    {
        for (int i = 0; i < tweenSettings.Length; i++)
        {
            PlayTween(tweenSettings[i], tweenSettings[i].endValue, tweenSettings[i].easeType);
        }
    }

    public void PlayTweensReverse()
    {
        for (int i = 0; i < tweenSettings.Length; i++)
        {
            PlayTween(tweenSettings[i], tweenSettings[i].startValue, Ease.InQuad);
        }
    }

    void SetValue(TweenType tweenType, Vector3 value)
    {
        switch (tweenType)
        {
            case TweenType.Move:
                rectTransform.anchoredPosition = value;
                break;
            case TweenType.Scale:
                transform.localScale = value;
                break;
            case TweenType.Fade:
                canvasGroup.alpha = value.x;
                break;
        }
    }

    void PlayTween(TweenSettings setting, Vector3 target, Ease ease)
    {
        Tween tween = null;

        switch (setting.tweenType)
        {
            case TweenType.Move:
                rectTransform.DOKill();
                tween = rectTransform.DOAnchorPos(target, setting.duration);
                break;
            case TweenType.Scale:
                transform.DOKill();
                tween = transform.DOScale(target, setting.duration);
                break;
            case TweenType.Fade:
                canvasGroup.DOKill();
                tween = canvasGroup.DOFade(target.x, setting.duration);
                break;
        }

        tween.SetEase(ease).SetUpdate(true);
    }
}
