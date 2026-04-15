using System;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class BlackScreen
{
    public event Action OnBlackScreenEnd;

    private readonly Image _blackScreen;
    private readonly float _duration;

    private Sequence _currentTween;

    public BlackScreen(Image blackScreen, float duration)
    {
        _blackScreen = blackScreen;
        _duration = duration;
    }

    public void BlackScreenActivate(bool isEmergence)
    {
        Color startColor = isEmergence ? new Color(0f, 0f, 0f, 0f) : new Color(0f, 0f, 0f, 1f);
        Color endColor = isEmergence ? new Color(0f, 0f, 0f, 1f) : new Color(0f, 0f, 0f, 0f);

        _blackScreen.color = startColor;

        _currentTween?.Kill();
        _currentTween = DOTween.Sequence()
            .Append(_blackScreen.DOColor(endColor, _duration))
            .OnComplete(() => OnBlackScreenEnd?.Invoke());
    }

    public void KillTween()
    {
        _currentTween?.Kill();
        _currentTween = null;
    }
}
