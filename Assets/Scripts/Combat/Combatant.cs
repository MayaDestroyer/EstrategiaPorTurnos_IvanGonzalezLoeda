using UnityEngine;

public enum Faction { Player, Enemy }

[RequireComponent(typeof(Health))]
public class Combatant : MonoBehaviour
{
    public Faction faction = Faction.Enemy;
    public WeaponStats weapon;
    public Transform eye;
    public Transform targetCenter;

    [Header("UI")]
    public Transform worldHealthBarAnchor;

    [HideInInspector] public Health health;

    void Awake()
    {
        health = GetComponent<Health>();
        if (eye == null) eye = transform;
        if (targetCenter == null)
        {
            Collider col = GetComponent<Collider>();
            if (col != null) {
                GameObject g = new GameObject("TargetCenter");
                g.transform.SetParent(transform, false);
                g.transform.position = col.bounds.center;
                targetCenter = g.transform;
            } else {
                targetCenter = transform;
            }
        }
    }
}
