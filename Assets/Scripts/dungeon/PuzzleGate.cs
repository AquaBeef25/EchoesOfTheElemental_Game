using UnityEngine;

public class PuzzleGate : MonoBehaviour
{
    public PuzzleActivator[] requiredActivators;
    public ElementalSwitch[] requiredSwitches;
    public bool startsOpen = false;
    public Color closedColor = new Color(0.2f, 0.6f, 1f, 0.8f);
    public Color openColor = new Color(0.2f, 1f, 0.4f, 0.35f);

    public bool IsOpen => isOpen;

    private Collider2D[] gateColliders;
    private SpriteRenderer spriteRenderer;
    private bool isOpen;

    private void Awake()
    {
        gateColliders = GetComponentsInChildren<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        isOpen = startsOpen;
    }

    private void OnEnable()
    {
        SubscribeToRequiredActivators();
        UpdateGateState();
    }

    private void OnDisable()
    {
        UnsubscribeFromRequiredActivators();
    }

    private void SubscribeToRequiredActivators()
    {
        SubscribeToActivators(requiredActivators);
        SubscribeToActivators(requiredSwitches);
    }

    private void SubscribeToActivators(PuzzleActivator[] activators)
    {
        if (activators == null)
        {
            return;
        }

        foreach (PuzzleActivator activator in activators)
        {
            if (activator != null)
            {
                activator.OnStateChanged += UpdateGateState;
            }
        }
    }

    private void UnsubscribeFromRequiredActivators()
    {
        UnsubscribeFromActivators(requiredActivators);
        UnsubscribeFromActivators(requiredSwitches);
    }

    private void UnsubscribeFromActivators(PuzzleActivator[] activators)
    {
        if (activators == null)
        {
            return;
        }

        foreach (PuzzleActivator activator in activators)
        {
            if (activator != null)
            {
                activator.OnStateChanged -= UpdateGateState;
            }
        }
    }

    private void UpdateGateState()
    {
        bool hasActivators = HasActivators(requiredActivators);
        bool hasSwitches = HasActivators(requiredSwitches);

        if (!hasActivators && !hasSwitches)
        {
            SetOpen(startsOpen);
            return;
        }

        if (!AreAllActivatorsActive(requiredActivators) || !AreAllActivatorsActive(requiredSwitches))
        {
            SetOpen(false);
            return;
        }

        SetOpen(true);
    }

    private bool HasActivators(PuzzleActivator[] activators)
    {
        return activators != null && activators.Length > 0;
    }

    private bool AreAllActivatorsActive(PuzzleActivator[] activators)
    {
        if (activators == null)
        {
            return true;
        }

        foreach (PuzzleActivator activator in activators)
        {
            if (activator == null || !activator.IsActive)
            {
                return false;
            }
        }

        return true;
    }

    private void SetOpen(bool open)
    {
        if (isOpen == open)
        {
            ApplyState();
            return;
        }

        isOpen = open;
        ApplyState();
        Debug.Log($"{name} {(isOpen ? "opened" : "closed")}.");
    }

    private void ApplyState()
    {
        foreach (Collider2D gateCollider in gateColliders)
        {
            gateCollider.enabled = !isOpen;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = isOpen ? openColor : closedColor;
        }
    }
}
