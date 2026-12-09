using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class RecipeButtonInteraction : MonoBehaviour, ILeftClickable, IHoverable
{
    [SerializeField] private Sprite clickedSprite;
    private Sprite originalSprite;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalSprite = spriteRenderer.sprite;
    }
    public void OnLeftClick()
    {
        TextController.Instance.removePriorityFromQueue(0);

        string recipes = GameManager.Instance.RecipeManager.NextPageFoundRecipes();
        
        if (recipes.Equals(""))
            recipes = "No Discovered Recipes.";
        TextController.Instance.QueueNewText(recipes, 0);

        if (clickedSprite != null)
        {
            spriteRenderer.sprite = clickedSprite;
        }
    }

    public void OnHoverEnter()
    {
        TextController.Instance.removePriorityFromQueue(0);
        TextController.Instance.QueueNewText(HoverMessage, 0);
    }

    public void OnHoverExit()
    {
        TextController.Instance.removeFromQueue(HoverMessage);
        GameManager.Instance.RecipeManager.ResetPage();

        if (spriteRenderer.sprite != originalSprite)
        {
            spriteRenderer.sprite = originalSprite;
        }
    }
    public string HoverMessage => "Click for Discovered Recipes.";


}
