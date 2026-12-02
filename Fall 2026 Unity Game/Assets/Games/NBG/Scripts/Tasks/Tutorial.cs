using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Tutorial : TaskList
{
    [SerializeField] private List<string> stageText = new();
    private bool _complete = false;

    [SerializeField] private MachineData hammerData;
    
    public override void InitalizeTask()
    {
        InitTasks();
        QueueNextStage(0);   
        OnTaskComplete += QueueNextStage;

        GameManager.Instance.conveyorManager.MachineAdd += machine =>
        {
            if (machine.GetData().Equals(hammerData) && GetCurrentTaskIndex() == 0)
            {
                CompleteTask();
            }
        };
        
        //TODO: Add machine remove
        Debug.LogWarning("No Stage 2: Machine removal");
        
        TextController.Instance.OnScreenClick += () =>
        {
            if (GetCurrentTaskIndex() > 2)
                CompleteTask();
        };
    }

    private void InitTasks()
    {
        foreach (var task in stageText.Select(text => new Task()))
        {
            AddTask(task);
        }
    }

    private void QueueNextStage(int taskIdx)
    {
        if (taskIdx > stageText.Count - 1)
        {
            _complete = true;
            ClearLastText();
        }
        
        if (_complete) return;
        
        if (taskIdx > 0)
        {
            ClearLastText();
        }
        
        TextController.Instance.QueueNewText(stageText[taskIdx], TextController.Priorities.Tutorial);
        
    }

    private void ClearLastText()
    {
        TextController.Instance.removeFromQueue(stageText[GetCurrentTaskIndex() - 1]);
    }
}