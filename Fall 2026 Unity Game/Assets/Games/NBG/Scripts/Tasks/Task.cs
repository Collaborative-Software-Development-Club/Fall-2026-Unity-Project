using System;
using UnityEngine;
public class Task
{
    public Action OnCompleteTask;
    public void CompleteTask() => IsComplete = true;
    private bool IsComplete = false;
}
