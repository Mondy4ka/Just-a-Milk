using UnityEngine;

public abstract class Screamer : MonoBehaviour
{
    [SerializeField] private TriggerOnPlayer _trigger;

    public virtual void Initialize() => _trigger.OnTrigger += Activate;

    public virtual void Deinitialize() => _trigger.OnTrigger -= Activate;

    protected abstract void Activate();
}