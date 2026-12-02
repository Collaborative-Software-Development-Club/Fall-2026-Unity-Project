using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using UnityEngine;

public class ConveyorManager : MonoBehaviour
{
    private List<List<ConveyorSection>> conveyors = new();

    [SerializeField] private float moveInterval = 0.5f;

    private struct MachineIndex
    {
        public Machine machine;
        public int index;
        public MachineIndex(Machine machine, int index)
        {
            this.machine = machine;
            this.index = index;
        }
    }


    // TODO: change this into a conveyorable event
    public Action<Machine> MachineAdd;

    private List<MachineIndex> allMachines = new List<MachineIndex>();

    private float _elapsed;

    public void AddConveyorable(int lineIndex, IConveyorable newConveyorable)
    {
        var conveyorSection = conveyors[lineIndex];

        if (conveyorSection.Count == 0)
        {
            var newSection = new ConveyorSection();
            conveyorSection.Add(newSection);
            newSection.AddConveyorable(newConveyorable);
            return;
        }

        var sectionToAddTo = conveyorSection[^1];

        if (sectionToAddTo.GetSectionFull())
        {
            sectionToAddTo = new ConveyorSection();
            conveyors[lineIndex].Add(sectionToAddTo);
        }

        bool success = sectionToAddTo.AddConveyorable(newConveyorable);
        if (success && newConveyorable is Machine)
        {
            allMachines.Add(new MachineIndex((Machine)newConveyorable, lineIndex));
            MachineAdd?.Invoke((Machine)newConveyorable);
        }

    }

    /// <summary>
    /// Swaps a belt tile for a machine so items on that tile enter the machine.
    /// </summary>
    public bool ReplaceWithMachine(Conveyor target, Machine machine)
    {
        if (target == null || machine == null) return false;

        for (int lineIdx = 0; lineIdx < conveyors.Count; lineIdx++)
        {
            List<ConveyorSection> chain = conveyors[lineIdx];
            for (int sectionIdx = 0; sectionIdx < chain.Count; sectionIdx++)
            {
                if (!chain[sectionIdx].ReplaceConveyorable(target, machine)) continue;

                allMachines.Add(new MachineIndex(machine, lineIdx));
                MachineAdd?.Invoke(machine);
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Swaps a machine with the given conveyor
    /// </summary>
    /// <param name="target">The given machine to replace</param>
    /// <param name="conveyor">The conveyor to replace it with</param>
    /// <returns>If the operation succedded</returns>
    public bool ReplaceMachineWithConveyor(Machine target, Conveyor conveyor)
    {
        Debug.LogWarning("Replace machine not implemented");
        return true;
    }

    public void AddNewChain(List<ConveyorSection> newChain)
    {
        conveyors.Add(newChain);
    }

    public IConveyorable RemoveLastConveyor(int lineIndex)
    {
        IConveyorable removedConveyorable = conveyors[lineIndex][^1].RemoveLastConveyorable();
        if (removedConveyorable is Machine)
        {
            allMachines.Remove(new MachineIndex((Machine)removedConveyorable, lineIndex));
        }
        return removedConveyorable;
    }

    private void FixedUpdate()
    {
        _elapsed += Time.deltaTime;

        if (!(_elapsed >= moveInterval)) return;

        _elapsed = 0;
        AdvanceItems();
    }

    private void AdvanceItems()
    {
        if (conveyors.Count == 0) return;

        // This goes through all conveyor chains in the game
        foreach (var chains in conveyors)
        {
            // This goes through a chain of conveyors
            for (int i = chains.Count - 1; i >= 0; i--)
            {
                ConveyorSection next = i + 1 < chains.Count ? chains[i + 1] : null;
                chains[i].Advance(next);
            }
        }
    }
    /// <summary>
    /// Splits a conveyor line at the specified conveyor
    /// TODO: AI GENERATED REMAKE WITH BETTER PERFORMANCE (this shouldn't be a triple for loop, could be optimized with dict / key system)
    /// </summary>
    public (int firstConveyorIndex, int secondConveyorIndex) SplitLineAtConveyor(Conveyor targetConveyor)
    {
        for (int lineIdx = 0; lineIdx < conveyors.Count; lineIdx++)
        {
            List<ConveyorSection> currentChain = conveyors[lineIdx];
            
            for (int sectionIdx = 0; sectionIdx < currentChain.Count; sectionIdx++)
            {
                ConveyorSection section = currentChain[sectionIdx];
                
                if (section.GetConveyors().Contains(targetConveyor))
                {
                    List<ConveyorSection> newChain = new List<ConveyorSection>();

                    for (int i = sectionIdx; i < currentChain.Count; i++)
                    {
                        newChain.Add(currentChain[i]);
                    }

                    currentChain.RemoveRange(sectionIdx, currentChain.Count - sectionIdx);

                    AddNewChain(newChain);

                    return (lineIdx, conveyors.Count - 1);
                }
            }
        }

        return (-1, -1); 
    }

    public void CombineLines(int firstLineIndex, int secondLineIndex)
    {
        conveyors[firstLineIndex].AddRange(conveyors[secondLineIndex]);
        conveyors.RemoveAt(secondLineIndex);
    }
    
    
}
