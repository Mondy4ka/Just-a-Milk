using UnityEngine;

public class TasksManager : MonoBehaviour
{
    [SerializeField] private TasksChapter _chapter;

    public void Initialize()
    {
        _chapter.Initialize();
    }
}