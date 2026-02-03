using UnityEngine;

[CreateAssetMenu(fileName = "WeaponStats", menuName = "Combat/WeaponStats")]
public class WeaponStats : ScriptableObject
{
    [Header("Daño y Alcance")]
    public int minDamage = 5;
    public int maxDamage = 10;
    public float maxRange = 15f;

    [Header("Coste de Acción")]
    public int apCost = 1;

    [Header("Ajuste de Precisión por Distancia")]
    public float shortRangeMax = 5f;
    public float mediumRangeMax = 12f;
    public float longRangeMax = 20f;

    public int shortRangeHitChance = 85;
    public int mediumRangeHitChance = 65;
    public int longRangeHitChance = 45;

    // 🔹 CORRECCIÓN: Propiedad esperada por UI/IA
    public float ExpectedDamage => (minDamage + maxDamage) / 2f;
}
