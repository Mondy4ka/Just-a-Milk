using System;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public event Action OnInteract;

    public string Name => _name;

    [SerializeField] protected string _name;

    public virtual void Interact(PlayerInteractive interactive) => OnInteract?.Invoke();
}