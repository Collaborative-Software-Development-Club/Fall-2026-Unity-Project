using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public abstract class TaskList : MonoBehaviour
{

    private List<Task> tasks = new List<Task>();
    private int currentTask = 0;

    public Action<int> OnTaskComplete;

    private void Start()
    {
       InitalizeTask(); 
    }

    public bool AddTask(Task task)
    {
        if (tasks.Contains(task))
            return false;

        tasks.Add(task);
        return true;
    }

    public bool RemoveTask(Task task)
    {
        return tasks.Remove(task);
    }

    public void CompleteTask()
    {
        if (tasks.Count <= 0) return;
        
        tasks[currentTask].CompleteTask();

        currentTask += 1;
        OnTaskComplete?.Invoke(currentTask);
    }
    
    public int GetCurrentTaskIndex() => currentTask;
    public Task CurrentTask => tasks[currentTask];

    public abstract void InitalizeTask();
}
