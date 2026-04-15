using UnityEngine;

public class Item : Interactable
{
    [SerializeField] private float _throwForce;

    private Rigidbody _rb;
    private Collider[] _colliders;
    private bool _isInteractLocked;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _colliders = GetComponents<Collider>();
    }

    public override void Interact(PlayerInteractive interactive)
    {
        if (_isInteractLocked) return;

        base.Interact(interactive);
        interactive.Hand.PickUpItem(this);
    }

    public void PickUp(Transform parent)
    {
        SetPhysics(true, false);
        transform.SetParent(parent);
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.Euler(Vector3.zero));
    }

    public void Drop(Vector3 direction)
    {
        SetPhysics(false, true);
        transform.SetParent(null);
        _rb.AddForce(direction * _throwForce, ForceMode.Impulse);
    }

    private void SetPhysics(bool isKinematic, bool isColliders)
    {
        _rb.isKinematic = isKinematic;

        foreach (var collider in _colliders)
        {
            collider.enabled = isColliders;
        }
    }

    public void SetBlockInteract(bool isLock)
    {
        _isInteractLocked = isLock;

        if (_isInteractLocked == true)
            SetPhysics(true, false);
        else
            SetPhysics(false, true);
    }
}