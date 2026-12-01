using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// This is a handmade script to generate a certain conveyor this shouldn't be used more than once
/// </summary>
public class ConveyorGenerator : MonoBehaviour
{
    public static GameObject ItemPrefab { get; private set; }

    public GameObject conveyorPrefab;
    public GameObject itemPrefab;

    private void Awake()
    {
        ItemPrefab = itemPrefab;
    }
    
    [Header("Generation Settings")]
    [SerializeField]private Vector2Int size = new Vector2Int(20, 5);
    [SerializeField] private Vector2 _cellOffset = new Vector2(-20, -5);
    
    private List<ConveyorSection> _chain = new();
    private List<ConveyorRenderer> _conveyorRenderers = new();
    public List<ItemDataQuantity> itemsToGenerate = new();

    [Header("Conveyor Sprites")]
    [SerializeField] private Sprite conveyorVerticalSprite;
    [SerializeField] private Sprite conveyorHorizontalSprite;
    [SerializeField] private Sprite conveyorTopRightSprite;
    [SerializeField] private Sprite conveyorTopLeftSprite;
    [SerializeField] private Sprite conveyorBottomRightSprite;
    [SerializeField] private Sprite conveyorBottomLeftSprite;
    
    private void Start()
    {
        GenerateConveyors();
        GenerateItems();
    }

    private void GenerateConveyors()
    {
        ConveyorSection section = new ConveyorSection();
        
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                if(x != 0 && x != size.x - 1 && y != 0 && y != size.y - 1) continue;

                if (section.GetSectionFull())
                {
                    _chain.Add(section);
                    section = new ConveyorSection();
                }

               
                Conveyor conveyor = new Conveyor();
               
                ConveyorRenderer conveyorRenderer = Instantiate(conveyorPrefab).GetComponent<ConveyorRenderer>();
                conveyorRenderer.transform.position = new Vector3(transform.position.x + x + (_cellOffset.x * x), transform.position.y + y + (_cellOffset.y * y), 0);
                
                conveyorRenderer.SetConveyor(conveyor);
                _conveyorRenderers.Add(conveyorRenderer);

                conveyorRenderer.transform.name = $"Conveyor({x},{y})";
                
                Vector2 moveDir = Vector2.zero;

                if (y == 0 && x != size.x - 1)
                {
                    moveDir = Vector2.right;
                    conveyorRenderer.SetSprite(conveyorHorizontalSprite);
                }
                else if (x == size.x - 1 && y != size.y - 1)
                {
                    moveDir = Vector2.up;
                    conveyorRenderer.SetSprite(conveyorVerticalSprite);
                }
                else if (y == size.y - 1 && x != 0)
                {
                    moveDir = Vector2.left;
                    conveyorRenderer.SetSprite(conveyorHorizontalSprite);
                }
                else if (x == 0)
                {
                    moveDir = Vector2.down;
                    conveyorRenderer.SetSprite(conveyorVerticalSprite);
                }
                
                // Texture Corners / Special Cases
                if (y == 0 && x == 0)
                {
                    conveyorRenderer.SetSprite(conveyorBottomLeftSprite);
                }
                else if (y == size.y - 1 && x == 0)
                {
                    conveyorRenderer.SetSprite(conveyorTopLeftSprite);
                }
                else if (y == 0 && x == size.x - 1)
                {
                    conveyorRenderer.SetSprite(conveyorBottomRightSprite);
                }
                else if (y == size.y - 1 && x == size.x - 1)
                {
                    conveyorRenderer.SetSprite(conveyorTopRightSprite);
                }


                conveyorRenderer.SetDirection(moveDir);
                   
                section.AddConveyorable(conveyor);
            }
        }
        
        _chain.Add(section);
        GameManager.Instance.conveyorManager.AddNewChain(_chain);
    }

    private void GenerateItems()
    {
        List<ConveyorRenderer> availableConveyors =
            _conveyorRenderers.Where(cr => cr.GetConveyor().HasSpace()).ToList();

        if (availableConveyors.Count == 0) return;

        foreach (var itemQuantity in itemsToGenerate)
        {
            for (int i = 0; i < itemQuantity.Quantity; i++)
            {
                if (availableConveyors.Count == 0) break;

                int randomIndex = Random.Range(0, availableConveyors.Count);
                ConveyorRenderer targetRenderer = availableConveyors[randomIndex];
                Conveyor conveyor = targetRenderer.GetConveyor();

                GameObject itemObj = Instantiate(itemPrefab);
                ConveyorItemRenderer itemRenderer = itemObj.GetComponent<ConveyorItemRenderer>();
                Item visualItem = ItemFactory.CreateItemFromSO(itemQuantity.ItemData);

                if (itemQuantity.ItemData is BoxData { openItem: MachineData machine })
                {
                    UnboxableConveyorItem unboxableConveyorItem = itemObj.AddComponent<UnboxableConveyorItem>();
                    unboxableConveyorItem.OnRightClickEvent += () => MachinePlace.Place(machine, unboxableConveyorItem);
                    unboxableConveyorItem.SetSpriteRenderer(itemRenderer.GetSpriteRenderer);
                    
                    Destroy(itemRenderer);
                    itemRenderer = unboxableConveyorItem;
                }

                itemRenderer.SetItem(visualItem);
                itemRenderer.SetSprite(visualItem != null ? visualItem.GetIcon() : itemQuantity.ItemData.icon);

                int slotIndex = conveyor.GetSize();
                float slotSpacing = 0.25f;
                Vector3 basePos = targetRenderer.transform.position;
                Vector3 slotOffset = new Vector3(targetRenderer.GetDirection().x, targetRenderer.GetDirection().y, 0) * (slotIndex - 1) * slotSpacing;                
                
                itemObj.transform.position = basePos + slotOffset;

                conveyor.AddItemQuantityToPart(new ItemQuantity(ItemFactory.CreateItemFromSO(itemQuantity.ItemData), 1));

                if (conveyor.HasSpace()) continue;

                availableConveyors.RemoveAt(randomIndex);
            }
        }
    }

    private int SumConveyorPool(List<ConveyorSection> sections) {
        int conveyorPool = 0;

        foreach (var section in sections)
        {
            foreach (var conveyor in section.GetConveyors())
            {
                conveyorPool += conveyor.GetSize();
            }
        }

        return conveyorPool;
    }
}
