using UnityEngine;

public class APSystem : MonoBehaviour
{
    [Header("Action Points (AP)")]
    public int maxAP = 2;          // AP total por turno
    public int CurrentAP { get; private set; }

    void Start()
    {
        ResetAP();
    }

    // Restablece los AP al inicio del turno
    public void ResetAP()
    {
        CurrentAP = maxAP;
    }

    // Gasta AP y devuelve si la acci�n fue v�lida
    public bool SpendAP(int amount)
    {
        if (amount > CurrentAP)
            return false;

        CurrentAP -= amount;
        return true;
    }

    // Comprueba si tiene suficientes AP sin gastarlos
    public bool HasEnoughAP(int amount)
    {
        return CurrentAP >= amount;
    }

    public int MaxAP => maxAP;
}
