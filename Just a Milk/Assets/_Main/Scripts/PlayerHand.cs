using System;
using UnityEngine;

[Serializable]
public class PlayerHand
{
    public Item CurrentItem { get; private set; }

    private readonly Transform _handPosition;
    private readonly InputManager _inputManager;

    public PlayerHand(InputManager inputManager, Transform handPosition)
    {
        _inputManager = inputManager;
        _handPosition = handPosition;
    }

    public void Initialize() => _inputManager.OnDropInput += DropItem;

    public void Deinitialize() => _inputManager.OnDropInput -= DropItem;

    public void PickUpItem(Item newItem)
    {
        if (CurrentItem != null)
        {
            CurrentItem.Drop(_handPosition.forward);
        }

        CurrentItem = newItem;
        CurrentItem.PickUp(_handPosition);
    }

    public void DropItem()
    {
        if (CurrentItem == null) return;

        CurrentItem.Drop(_handPosition.forward);
        CurrentItem = null;
    }
}