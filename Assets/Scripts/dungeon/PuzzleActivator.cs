using System;
using UnityEngine;

public abstract class PuzzleActivator : MonoBehaviour
{
    public abstract bool IsActive { get; }
    public event Action OnStateChanged;

    protected void NotifyStateChanged()
    {
        OnStateChanged?.Invoke();
    }
}
