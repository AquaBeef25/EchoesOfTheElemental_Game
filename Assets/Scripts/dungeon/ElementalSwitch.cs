using UnityEngine;

public class ElementalSwitch : PuzzleActivator
{
    public ElementType requiredElement = ElementType.Fire;
    public bool startsActive = false;
    public float activeDuration = 0f;
    public Color inactiveColor = Color.gray;
    public Color activeColor = Color.green;
    public Color wrongHitColor = Color.red;

    public override bool IsActive => isActive;

    private SpriteRenderer spriteRenderer;
    private bool isActive;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        isActive = startsActive;
        ApplyColor();
    }

    public bool TryActivateWith(ElementType elementCast)
    {
        if (elementCast != requiredElement)
        {
            FlashWrongElement();
            Debug.Log($"Wrong element for {name}. Need {requiredElement}, got {elementCast}.");
            return false;
        }

        Activate();
        return true;
    }

    public void Activate()
    {
        CancelInvoke(nameof(Deactivate));

        bool wasActive = isActive;
        isActive = true;
        ApplyColor();

        if (!wasActive)
        {
            NotifyStateChanged();
        }

        if (activeDuration > 0f)
        {
            Invoke(nameof(Deactivate), activeDuration);
        }
    }

    public void Deactivate()
    {
        if (!isActive)
        {
            return;
        }

        isActive = false;
        ApplyColor();
        NotifyStateChanged();
    }

    private void FlashWrongElement()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        spriteRenderer.color = wrongHitColor;
        Invoke(nameof(ApplyColor), 0.25f);
    }

    private void ApplyColor()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = IsActive ? activeColor : inactiveColor;
        }
    }
}
