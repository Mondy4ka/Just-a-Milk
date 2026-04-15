using System;
using UnityEngine;

public class SceneSwitcherTrigger : Interactable
{
    public new event Action<SceneType> OnInteract;

    [SerializeField] private SceneType _nextScene;

    private bool _isActive = true;

    public override void Interact(PlayerInteractive interactive)
    {
        if (_isActive == false) return;

        OnInteract?.Invoke(_nextScene);
    }

    public void SetActive(bool isActive) => _isActive = isActive;
}