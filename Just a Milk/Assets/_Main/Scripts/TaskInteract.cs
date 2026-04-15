using UnityEngine;

public class TaskInteract : Task
{
    [SerializeField] private Interactable _interactable;

    protected override void SubscribeEvents()
    {
        if (_interactable == null) return;

        _interactable.OnInteract += Complete;
    }

    protected override void UnsubscribeEvents()
    {
        if (_interactable == null) return;

        _interactable.OnInteract -= Complete;
    }
}