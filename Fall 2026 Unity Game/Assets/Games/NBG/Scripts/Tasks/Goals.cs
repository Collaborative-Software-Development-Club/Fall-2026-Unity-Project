using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class Goals : TaskList 
{
    [SerializeField] private List<ItemData> goalList = new List<ItemData>();
    private string currentText;
    
    // This should be a simple hook into all machines
    public override void InitalizeTask()
    {
        /*
        * Goals
        * 
        * Cermaic 
        * Furnace
        * Crucible
        * Pig Iron
        * Steel Ingot
        * Gear Mold
        * Gearbox
        * Mixer
        * Grinder
        * Portal Fluid
        */

        foreach (var task in goalList.Select(goal => new Task()))
        {
            AddTask(task);
        }

        UpdateGoalText();
        GameManager.Instance.conveyorManager.MachineAdd += machine =>
        {
            machine.OnCraft += (recipe, data) =>
            {
                var targetGoal = goalList[GetCurrentTaskIndex()];
                
                foreach (var outputs in recipe.GetOutputs.Where(outputs => outputs.ItemData == targetGoal))
                {
                    if(!string.IsNullOrEmpty(currentText))
                        TextController.Instance.removeFromQueue(currentText);
                    
                    CompleteTask(); 
                    
                    if(GetCurrentTaskIndex() < goalList.Count)
                        UpdateGoalText();
                }
            };
        };
    }

    private void UpdateGoalText()
    {
        currentText = "Current Goal:\n" + goalList[GetCurrentTaskIndex()].getName();
        TextController.Instance.QueueNewText(currentText, TextController.Priorities.Goal);
    }
    
}
