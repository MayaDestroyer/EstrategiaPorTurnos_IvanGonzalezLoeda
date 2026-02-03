using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "EnemyData")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public int maxHP;
    public int minDamage;
    public int maxDamage;
    public int apCost;
    public float maxRange;
}
