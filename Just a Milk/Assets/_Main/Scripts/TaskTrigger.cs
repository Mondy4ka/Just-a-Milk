using UnityEngine;

public class TaskTrigger : Task
{
    [SerializeField] private TriggerOnPlayer _trigger;

    protected override void SubscribeEvents()
    {
        if (_trigger == null) return;

        _trigger.OnTrigger += Complete;
    }

    protected override void UnsubscribeEvents()
    {
        if (_trigger == null) return;

        _trigger.OnTrigger -= Complete;
    }
}