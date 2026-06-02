using UnityEngine;

public class ElementalSequenceLock : PuzzleActivator
{
    public ElementType[] requiredSequence = { ElementType.Fire, ElementType.Water, ElementType.Earth };
    public bool resetOnWrongElement = true;
    public Color inactiveColor = Color.gray;
    public Color progressColor = Color.yellow;
    public Color solvedColor = Color.green;
    public Color wrongHitColor = Color.red;

    public override bool IsActive => isSolved;
    public int CurrentStep => currentStep;

    private SpriteRenderer spriteRenderer;
    private int currentStep;
    private bool isSolved;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        ApplyColor();
    }

    public bool TryAdvanceWith(ElementType elementCast)
    {
        if (isSolved)
        {
            return true;
        }

        if (requiredSequence == null || requiredSequence.Length == 0)
        {
            Debug.LogWarning($"{name} has no required sequence.");
            return false;
        }

        ElementType expectedElement = requiredSequence[currentStep];

        if (elementCast != expectedElement)
        {
            Debug.Log($"Wrong sequence for {name}. Need {expectedElement}, got {elementCast}.");
            FlashWrongElement();

            if (resetOnWrongElement)
            {
                currentStep = 0;
            }

            return false;
        }

        currentStep++;
        Debug.Log($"{name} sequence step {currentStep}/{requiredSequence.Length}: {elementCast}.");

        if (currentStep >= requiredSequence.Length)
        {
            Solve();
        }
        else
        {
            ApplyColor();
        }

        return true;
    }

    public void ResetSequence()
    {
        bool wasSolved = isSolved;
        currentStep = 0;
        isSolved = false;
        ApplyColor();

        if (wasSolved)
        {
            NotifyStateChanged();
        }
    }

    private void Solve()
    {
        isSolved = true;
        ApplyColor();
        Debug.Log($"{name} solved.");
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
        if (spriteRenderer == null)
        {
            return;
        }

        if (isSolved)
        {
            spriteRenderer.color = solvedColor;
        }
        else if (currentStep > 0)
        {
            spriteRenderer.color = progressColor;
        }
        else
        {
            spriteRenderer.color = inactiveColor;
        }
    }
}
