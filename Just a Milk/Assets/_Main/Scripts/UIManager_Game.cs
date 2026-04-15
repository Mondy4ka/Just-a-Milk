using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager_Game : MonoBehaviour
{
    public PlayerUI PlayerUI {  get; private set; }
    public BlackScreen BlackScreen { get; private set; }

    [Header("InteractableUI Settings")]
    [SerializeField] private TMP_Text _interactableInfoText;

    [Header("BlackScreen Settings")]
    [SerializeField] private Image _blackScreen;
    [SerializeField] private float _durationAnimation;

    public void Initialize(PlayerInteractive playerInteractive)
    {
        PlayerUI = new(playerInteractive, _interactableInfoText);
        BlackScreen = new(_blackScreen, _durationAnimation);

        PlayerUI.Initialize();
    }

    private void Start()
    {
        BlackScreen.BlackScreenActivate(false);
    }

    private void OnDestroy()
    {
        PlayerUI.Deinitialize();
    }
}