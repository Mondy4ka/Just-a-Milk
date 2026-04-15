using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    [SerializeField] private SceneDictionaryPair[] _scenes;
    [SerializeField] private SceneSwitcherTrigger[] _triggers;

    private BlackScreen _blackScreen;
    private bool _isLoading;

    public void Initialize(BlackScreen blackScreen)
    {
        _blackScreen = blackScreen;
        foreach (SceneSwitcherTrigger trigger in _triggers)
            trigger.OnInteract += LoadScene;
    }

    public void Deinitialize()
    {
        foreach (SceneSwitcherTrigger trigger in _triggers)
            trigger.OnInteract -= LoadScene;
    }

    public void LoadScene(SceneType scene)
    {
        if (_isLoading) return;

        var loadScene = _scenes.FirstOrDefault(s => s.SceneType == scene);
        if (loadScene == null) return;

        _isLoading = true;

        _blackScreen.BlackScreenActivate(true);
        _blackScreen.OnBlackScreenEnd += LoadSceneInternal;

        void LoadSceneInternal()
        {
            _blackScreen.OnBlackScreenEnd -= LoadSceneInternal;
            _blackScreen.KillTween();
            SceneManager.LoadScene(loadScene.SceneName);
        }
    }

    private void OnDestroy() => Deinitialize();
}