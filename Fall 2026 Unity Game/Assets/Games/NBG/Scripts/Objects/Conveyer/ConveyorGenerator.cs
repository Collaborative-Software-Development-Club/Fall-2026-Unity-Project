using System.Collections;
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

    [Header("Ongoing Supply")]
    [Tooltip("Basic materials fed onto the belt over time so the factory never runs dry. " +
             "Each entry is dropped every spawnInterval seconds (one random pick per tick).")]
    [SerializeField] private List<ItemData> ongoingMaterials = new();

    [Tooltip("Seconds between each trickle of ongoing material. 0 or less turns the trickle off.")]
    [SerializeField] private float spawnInterval = 5f;

    [Tooltip("How many materials to drop each interval (each is a random pick from the list).")]
    [Min(1)] [SerializeField] private int materialsPerTick = 1;

    [Tooltip("Stop trickling once this many belt tiles are already occupied, so the belt " +
             "doesn't overflow. Set to 0 to never cap.")]
    [SerializeField] private int maxItemsOnBelt = 0;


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

        if (spawnInterval > 0f && ongoingMaterials.Count > 0)
            StartCoroutine(TrickleMaterials());
    }

    // Feeds basic materials onto the belt over time so the factory keeps running
    // instead of grinding to a halt once the starting items are used up.
    private IEnumerator TrickleMaterials()
    {
        WaitForSeconds wait = new WaitForSeconds(spawnInterval);

        while (true)
        {
            yield return wait;

            if (maxItemsOnBelt > 0 && CountOccupiedBeltTiles() >= maxItemsOnBelt)
                continue;

            for (int i = 0; i < materialsPerTick; i++)
            {
                ItemData material = ongoingMaterials[Random.Range(0, ongoingMaterials.Count)];
                if (!SpawnItemOnBelt(material))
                    break; // belt is full right now; try again next interval
            }
        }
    }

    // Counts how many conveyor tiles currently hold a logical item, used to cap the trickle.
    private int CountOccupiedBeltTiles()
    {
        PruneDestroyedRenderers();

        int count = 0;
        foreach (ConveyorRenderer cr in _conveyorRenderers)
        {
            Conveyor conveyor = cr.GetConveyor();
            if (conveyor != null && !conveyor.HasSpace())
                count++;
        }
        return count;
    }

    // Placing a machine destroys the ConveyorRenderer component on that tile (the
    // GameObject lives on with a MachineRenderer instead). The destroyed component
    // is left in this list as a Unity "fake null", and touching it throws
    // MissingReferenceException. Drop those entries so spawning never hits a dead tile.
    private void PruneDestroyedRenderers()
    {
        _conveyorRenderers.RemoveAll(cr => cr == null);
    }

    private void GenerateConveyors()
    {
        ConveyorSection section = new ConveyorSection();

        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                if (x != 0 && x != size.x - 1 && y != 0 && y != size.y - 1) continue;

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
        foreach (var itemQuantity in itemsToGenerate)
        {
            for (int i = 0; i < itemQuantity.Quantity; i++)
            {
                if (!SpawnItemOnBelt(itemQuantity.ItemData))
                    return; // no free belt space left
            }
        }
    }

    /// <summary>
    /// Spawns a single item (or machine box) onto a random belt tile that has space.
    /// Returns false if no belt tile is currently free.
    /// </summary>
    public bool SpawnItemOnBelt(ItemData itemData)
    {
        if (itemData == null) return false;

        // Drop any tiles whose ConveyorRenderer was destroyed by a machine placement,
        // and skip the null check in the filter, so we never call into a dead object.
        PruneDestroyedRenderers();

        List<ConveyorRenderer> availableConveyors =
            _conveyorRenderers.Where(cr => cr != null && cr.GetConveyor() != null && cr.GetConveyor().HasSpace()).ToList();

        if (availableConveyors.Count == 0) return false;

        int randomIndex = Random.Range(0, availableConveyors.Count);
        ConveyorRenderer targetRenderer = availableConveyors[randomIndex];
        Conveyor conveyor = targetRenderer.GetConveyor();

        GameObject itemObj = Instantiate(itemPrefab);
        ConveyorItemRenderer itemRenderer = itemObj.GetComponent<ConveyorItemRenderer>();
        Item visualItem = ItemFactory.CreateItemFromSO(itemData);

        if (itemData is BoxData { openItem: MachineData machine })
        {
            UnboxableConveyorItem unboxableConveyorItem = itemObj.AddComponent<UnboxableConveyorItem>();
            unboxableConveyorItem.OnRightClickEvent += () => MachinePlace.Place(machine, unboxableConveyorItem);
            unboxableConveyorItem.SetSpriteRenderer(itemRenderer.GetSpriteRenderer);

            Destroy(itemRenderer);
            itemRenderer = unboxableConveyorItem;
        }

        itemRenderer.SetItem(visualItem);
        itemRenderer.SetSprite(visualItem != null ? visualItem.GetIcon() : itemData.icon);

        int slotIndex = conveyor.GetSize();
        float slotSpacing = 0.25f;
        Vector3 basePos = targetRenderer.transform.position;
        Vector3 slotOffset = new Vector3(targetRenderer.GetDirection().x, targetRenderer.GetDirection().y, 0) * (slotIndex - 1) * slotSpacing;

        itemObj.transform.position = basePos + slotOffset;

        conveyor.AddItemQuantityToPart(new ItemQuantity(ItemFactory.CreateItemFromSO(itemData), 1));

        return true;
    }

    private int SumConveyorPool(List<ConveyorSection> sections)
    {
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
