using UnityEngine;

public class ElementalObstacle : MonoBehaviour
{
    public ElementType requiredElement = ElementType.Fire;
    public float destroyDelay = 0f;
    public Color wrongHitColor = Color.red;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private bool isDestroyed;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    public bool TryDestroyWith(ElementType elementCast)
    {
        if (isDestroyed)
        {
            return true;
        }

        if (elementCast != requiredElement)
        {
            FlashWrongElement();
            Debug.Log($"Wrong element for {name}. Need {requiredElement}, got {elementCast}.");
            return false;
        }

        isDestroyed = true;
        Debug.Log($"{name} destroyed with {elementCast}.");

        if (destroyDelay > 0f)
        {
            Invoke(nameof(DestroyObstacle), destroyDelay);
        }
        else
        {
            DestroyObstacle();
        }

        return true;
    }

    private void FlashWrongElement()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        spriteRenderer.color = wrongHitColor;
        Invoke(nameof(ResetColor), 0.25f);
    }

    private void ResetColor()
    {
        if (!isDestroyed && spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private void DestroyObstacle()
    {
        Destroy(gameObject);
    }
}
