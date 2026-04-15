using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TriggerOnPlayer : MonoBehaviour
{
    public event Action OnTrigger;

    [SerializeField] private bool _disableAfterActivation;

    private Player _player;
    private Collider _trigger;

    public void Initialize(Player player)
    {
        _player = player;
        _trigger = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == null || other.gameObject != _player) return;

        OnTrigger?.Invoke();

        if (_disableAfterActivation) SetActive(false);
    }

    public void SetActive(bool isActive) => _trigger.enabled = isActive;
}