using UnityEngine;

public class TaskPickUp : Task
{
    [SerializeField] private Item _item;

    protected override void SubscribeEvents()
    {
        if (_item == null) return;

        _item.OnInteract += Complete;
    }

    protected override void UnsubscribeEvents()
    {
        if (_item == null) return;

        _item.OnInteract -= Complete;
    }
}