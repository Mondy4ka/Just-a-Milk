using System;
using TMPro;
using UnityEngine;

public abstract class Task : MonoBehaviour
{
    public event Action OnCompleted;

    public bool IsComplete { get; private set; }

    [SerializeField] private string _description;
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Color _completedColor;

    public virtual void Initialize()
    {
        if (_text != null)
            _text.text = _description;

        SubscribeEvents();
    }

    protected virtual void Complete()
    {
        if (IsComplete) return;

        IsComplete = true;

        if (_text != null)
        {
            _text.fontStyle = FontStyles.Strikethrough;
            _text.color = _completedColor;
        }

        Deinitialize();
        OnCompleted?.Invoke();
    }

    public virtual void Deinitialize() => UnsubscribeEvents();

    protected abstract void SubscribeEvents();
    protected abstract void UnsubscribeEvents();

    protected virtual void OnDestroy() => Deinitialize();
}