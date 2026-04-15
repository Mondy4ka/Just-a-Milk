using System;
using UnityEngine;

[Serializable]
public class PlayerInteractive
{
    public event Action<Interactable> OnRayHit;

    public PlayerHand Hand { get; private set; }

    private readonly float _interactDistance;
    private readonly Transform _rayOrigin;
    private readonly LayerMask _layerMask;
    private readonly InputManager _inputManager;

    private Interactable _hitInteractable;

    public PlayerInteractive(InputManager inputManager, PlayerHand playerHand, float interactDistance, Transform rayOrigin, LayerMask layerMask)
    {
        _inputManager = inputManager;
        Hand = playerHand;
        _interactDistance = interactDistance;
        _rayOrigin = rayOrigin;
        _layerMask = layerMask;
    }

    public void Initialize() => _inputManager.OnInteractInput += Interact;

    public void Deinitialize() => _inputManager.OnInteractInput -= Interact;

    public void Update()
    {
        Ray ray = new(_rayOrigin.position, _rayOrigin.forward);
        Interactable hitInteractable = null;

        if (Physics.Raycast(ray, out RaycastHit hit, _interactDistance, _layerMask))
        {
            hit.transform.TryGetComponent(out hitInteractable);
        }

        if (hitInteractable != _hitInteractable)
        {
            _hitInteractable = hitInteractable;
            OnRayHit?.Invoke(_hitInteractable);
        }
    }

    private void Interact()
    {
        if (_hitInteractable == null) return;

        _hitInteractable.Interact(this);
    }
}