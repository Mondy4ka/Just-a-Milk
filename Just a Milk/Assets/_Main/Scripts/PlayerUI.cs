using TMPro;

public class PlayerUI
{
    private readonly TMP_Text _interactableInfoText;

    private readonly PlayerInteractive _playerInteractive;

    public PlayerUI(PlayerInteractive playerInteractive, TMP_Text interactableInfoText)
    {
        _playerInteractive = playerInteractive;
        _interactableInfoText = interactableInfoText;
    }

    public void Initialize()
    {
        _playerInteractive.OnRayHit += UpdateInteractableInfoText;
    }

    public void Deinitialize()
    {
        _playerInteractive.OnRayHit -= UpdateInteractableInfoText;
    }

    private void UpdateInteractableInfoText(Interactable interactable)
    {
        if (interactable == null)
        {
            _interactableInfoText.text = string.Empty;
            return;
        }

        _interactableInfoText.text = interactable.Name;
    }
}
