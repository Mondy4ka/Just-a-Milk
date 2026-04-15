using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TasksChapter : MonoBehaviour
{
    public event Action OnChapterCompleted;

    [SerializeField] private List<Task> _tasks;

    private Task _currentTask;

    public void Initialize()
    {
        foreach (var task in _tasks)
        {
            task.Initialize();
            task.gameObject.SetActive(false);
        }

        GetNextTask();
    }

    public void Deinitialize()
    {
        foreach (var task in _tasks)
        {
            task.Deinitialize();
            task.gameObject.SetActive(false);
        }

        _currentTask.OnCompleted -= SwitchTask;
    }

    public void SwitchTask()
    {
        _currentTask.OnCompleted -= SwitchTask;
        GetNextTask();
    }

    private void GetNextTask()
    {
        _currentTask = _tasks.FirstOrDefault(t => t.IsComplete == false);

        if (_currentTask == null)
        {
            OnChapterCompleted?.Invoke();
            return;
        }

        _currentTask.gameObject.SetActive(true);
        _currentTask.OnCompleted += SwitchTask;
    }
}