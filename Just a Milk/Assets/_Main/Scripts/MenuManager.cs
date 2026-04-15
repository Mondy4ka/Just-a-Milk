using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private SceneSwitcher _sceneSwitcher;
    [SerializeField] private UIManager_Menu _ui;

    private void Awake()
    {
        _ui.Initialize(this);
        _sceneSwitcher.Initialize(_ui.BlackScreen);
    }

    public void PlayGame()
    {
        Debug.Log("GameLoad");
        _sceneSwitcher.LoadScene(SceneType.Level1);
    }

    public void ExitGame()
    {
        Debug.Log("GameExit");
        Application.Quit();
    }
}