using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Clickable2D : MonoBehaviour
{
    [SerializeField] private bool highlight = true;

    private BaseLevelCotroller levelController;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private IInteractable interactable;

    private static Clickable2D currentHighlighted;

    private bool CanInteract => levelController != null && levelController.CanInteract;

    private bool previousCanInteract;

    private void Start()
    {
        levelController = BaseLevelCotroller.Instance;
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        interactable = GetComponent<IInteractable>();

        previousCanInteract = CanInteract;
    }

    private void Update()
    {
        if (previousCanInteract && !CanInteract)
        {
            RemoveHighlight();
        }
        previousCanInteract = CanInteract;

        if (!CanInteract)
        {
            return;
        }

        if (IsTopObjectUnderMouse())
        {
            SetHighlight();

            if (Input.GetMouseButtonDown(0))
            {
                interactable?.Interact();
            }
        }
        else
        {
            RemoveHighlight();
        }
    }



    private bool IsTopObjectUnderMouse()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D[] hits = Physics2D.RaycastAll(mousePos, Vector2.zero);

        if (hits.Length == 0)
        {
            return false;
        }

        Clickable2D topObject = null;
        int topLayerValue = int.MinValue;
        int topOrder = int.MinValue;

        for (int i = 0; i < hits.Length; i++)
        {
            Clickable2D clickable = hits[i].collider.GetComponent<Clickable2D>();
            if (clickable == null)
                continue;

            SpriteRenderer sr = clickable.spriteRenderer;
            int layerValue = SortingLayer.GetLayerValueFromID(sr.sortingLayerID);
            int order = sr.sortingOrder;

            if (layerValue > topLayerValue ||
               (layerValue == topLayerValue && order > topOrder))
            {
                topLayerValue = layerValue;
                topOrder = order;
                topObject = clickable;
            }
        }

        return topObject == this;
    }

    private void SetHighlight()
    {
        if (!highlight)
        {
            return;
        }

        if (currentHighlighted != null && currentHighlighted != this)
        {
            currentHighlighted.RemoveHighlight();
        }

        spriteRenderer.color = Color.yellow;
        currentHighlighted = this;
    }

    private void RemoveHighlight()
    {
        if (!highlight)
        {
            return;
        }

        if (currentHighlighted == this)
        {
            currentHighlighted = null;
        }

        spriteRenderer.color = originalColor;
    }
}
