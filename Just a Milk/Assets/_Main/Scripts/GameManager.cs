using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private InputManager _inputManager;
    [SerializeField] private SceneSwitcher _sceneSwitcher;
    [SerializeField] private UIManager_Game _uiManager;
    [SerializeField] private TasksManager _tasksManager;

    private void Awake()
    {
        _player.Initialize(_inputManager);
        _uiManager.Initialize(_player.PlayerInteractive);
        _sceneSwitcher.Initialize(_uiManager.BlackScreen);

        DontDestroyOnLoad(_inputManager);
        DontDestroyOnLoad(_sceneSwitcher);
    }
}
