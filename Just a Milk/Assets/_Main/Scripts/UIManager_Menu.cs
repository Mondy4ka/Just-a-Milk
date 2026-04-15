using UnityEngine;
using UnityEngine.UI;

public class UIManager_Menu : MonoBehaviour
{
    public BlackScreen BlackScreen { get; private set; }

    [Header("BlackScreen Settings")]
    [SerializeField] private Image _blackScreen;
    [SerializeField] private float _durationAnimation;

    [Header("Buttons")]
    [SerializeField] private Button _playGameButton;
    [SerializeField] private Button _exitButton;

    private MenuManager _menuManager;

    public void Initialize(MenuManager menuManager)
    {
        _menuManager = menuManager;
        BlackScreen = new(_blackScreen, _durationAnimation);

        _exitButton.onClick.RemoveAllListeners();
        _playGameButton.onClick.RemoveAllListeners();

        _exitButton.onClick.AddListener(_menuManager.ExitGame);
        _playGameButton.onClick.AddListener(_menuManager.PlayGame);
    }

    private void Start() => BlackScreen.BlackScreenActivate(false);
}