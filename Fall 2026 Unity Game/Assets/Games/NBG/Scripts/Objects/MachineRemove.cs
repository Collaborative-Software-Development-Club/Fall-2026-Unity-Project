using System.Collections.Generic;
using UnityEngine;

public class MachineRemove : MonoBehaviour, IRightClickable
{
    private Machine _machine;

    private Box boxxedMachine;
    private List<ItemQuantity> leftOverItems;

    public void SetMachine(Machine machine)
    {
        _machine = machine;
    }
    
    public void OnRightClick()
    {
        if (_machine.IsEmpty())
        {
            BoxMachine();
        }
        else
        {
            EmptyMachine();
        }
        
        CreateConveyor();
    }

    private void EmptyMachine()
    {
        foreach (var item in _machine.GetInputInventory().GetInventoryAsItemQuantityList())
            leftOverItems.Add(item);

        foreach (var item in _machine.GetOutputInventory().GetInventoryAsItemQuantityList())
            leftOverItems.Add(item);
        
        BoxMachine();
    }

    private void BoxMachine()
    {
        BoxData boxData = ScriptableObject.CreateInstance<BoxData>();
        boxData.openItem = _machine.GetData();
        
        boxxedMachine = new Box(boxData);
    }

    private void CreateConveyor()
    {
       Conveyor conveyor = new Conveyor();
       
       Debug.LogWarning("Create conveyor not implemented yet");
    }
}
