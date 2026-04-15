using UnityEngine;

public class Door : Interactable
{
    private Animator _animator;
    private bool _isOpen;
    private bool _isActive;

    private void Awake() => _animator = GetComponent<Animator>();

    public override void Interact(PlayerInteractive interactive)
    {
        base.Interact(interactive);
        Activate();
    }

    private void Activate()
    {
        if (_isActive) return;

        _isActive = true;
        _animator.SetBool("IsOpen", !_isOpen);
        _isOpen = !_isOpen;
    }

    public void UnlockUsage() => _isActive = false;
}