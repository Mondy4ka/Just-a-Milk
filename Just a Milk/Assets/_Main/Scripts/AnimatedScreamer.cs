using UnityEngine;

public class AnimatedScreamer : Screamer
{
    [SerializeField] private Animator _animator;
    [SerializeField] private string _activateTriggerName;

    protected override void Activate() => _animator.SetTrigger(_activateTriggerName);
}