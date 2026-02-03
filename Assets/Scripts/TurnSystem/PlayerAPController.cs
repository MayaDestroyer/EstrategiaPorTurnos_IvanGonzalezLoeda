using UnityEngine;
using System;

public class PlayerAPController : MonoBehaviour
{
    public int MaxAP { get; private set; } = 2;
    public int CurrentAP { get; private set; } = 2;

    public event Action<int, int> OnAPChanged; // params: current, max

    public void SetMaxAP(int max)
    {
        MaxAP = Mathf.Max(0, max);
        CurrentAP = MaxAP;
        OnAPChanged?.Invoke(CurrentAP, MaxAP);
    }

    public bool CanSpend(int cost) => cost <= CurrentAP;

    public bool SpendAP(int cost)
    {
        if (!CanSpend(cost)) return false;
        CurrentAP -= cost;
        OnAPChanged?.Invoke(CurrentAP, MaxAP);
        return true;
    }

    public void AddAP(int amount)
    {
        CurrentAP = Mathf.Clamp(CurrentAP + amount, 0, MaxAP);
        OnAPChanged?.Invoke(CurrentAP, MaxAP);
    }
}

