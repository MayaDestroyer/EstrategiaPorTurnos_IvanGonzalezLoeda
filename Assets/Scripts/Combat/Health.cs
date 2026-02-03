using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    [Header("Stats")]
    public float maxHP = 100f;
    public float currentHP;

    public event Action<float, float> OnHPChanged;
    public event Action OnDeath;

    [Header("Optional FX/SFX")]
    public GameObject deathVFX;
    public AudioClip deathSFX;
    public AudioClip hitSFX;

    private AudioSource audioSource;

    private void Awake()
    {
        currentHP = maxHP;
        audioSource = GetComponent<AudioSource>();
    }

    public void ApplyDamage(float value)
    {
        currentHP -= value;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        OnHPChanged?.Invoke(currentHP, maxHP);

        if (hitSFX != null && audioSource != null)
            audioSource.PlayOneShot(hitSFX);

        if (currentHP <= 0)
            Die();
    }

    public void HealToFull()
    {
        currentHP = maxHP;
        OnHPChanged?.Invoke(currentHP, maxHP);
    }

    private void Die()
    {
        if (deathVFX != null)
            Instantiate(deathVFX, transform.position, Quaternion.identity);

        if (deathSFX != null && audioSource != null)
            audioSource.PlayOneShot(deathSFX);

        var combatant = GetComponent<Combatant>();
        if (combatant != null) combatant.enabled = false;

        var healthBar = GetComponentInChildren<WorldHealthBar>();
        if (healthBar != null) healthBar.gameObject.SetActive(false);

        OnDeath?.Invoke();

        var agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent) agent.isStopped = true;

        foreach (var c in GetComponentsInChildren<Collider>())
            c.enabled = false;

        var turnManager = FindObjectOfType<TurnManager>();
        if (turnManager != null) turnManager.CheckVictoryDefeat();
    }
}
