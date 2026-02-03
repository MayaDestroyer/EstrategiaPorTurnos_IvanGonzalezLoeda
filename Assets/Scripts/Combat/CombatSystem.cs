using UnityEngine;
using System.Collections;

public class CombatSystem : MonoBehaviour
{
    public static CombatSystem Instance { get; private set; }

    [Header("Refs")]
    public LayerMask losMask;
    public UIManager uiManager;
    public TurnManager turnManager;

    public Texture2D reticleValid;
    public Texture2D reticleNoLOS;
    public Texture2D reticleOutOfRange;
    public Texture2D reticleNoAP;

    public ReticleController reticleController;

    [Header("Settings")]
    public KeyCode toggleFireModeKey = KeyCode.F;

    private Combatant currentShooter;
    private Combatant hoveredTarget;

    private bool fireMode = false;
    public bool IsFireModeActive() => fireMode;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        Instance = this;
    }

    public void ShootButtonPressed()
    {
        if (currentShooter != null && hoveredTarget != null)
            AttemptShoot(currentShooter, hoveredTarget);
        else
            uiManager?.ShowMessage("No hay objetivo seleccionado");
    }

    void Update()
    {
        if (turnManager == null) return;

        if (turnManager.CurrentTurn != TurnState.PlayerTurn)
        {
            if (fireMode) ExitFireMode();
            return;
        }

        if (Input.GetKeyDown(toggleFireModeKey))
        {
            if (!fireMode) EnterFireMode();
            else ExitFireMode();
        }

        if (!fireMode) return;

        var selected = ClickToMoveAP.SelectedCharacter;
        if (selected == null) { ExitFireMode(); return; }

        currentShooter = selected.GetComponent<Combatant>();
        if (currentShooter == null)
        {
            uiManager?.ShowMessage("El personaje no tiene Combatant");
            ExitFireMode();
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        hoveredTarget = null;

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Combatant c = hit.collider.GetComponentInParent<Combatant>();
            if (c != null && c != currentShooter && c.faction != currentShooter.faction)
                hoveredTarget = c;
        }

        UpdateReticleAndTooltip();

        if (Input.GetMouseButtonDown(0) && hoveredTarget != null)
            AttemptShoot(currentShooter, hoveredTarget);

        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            ExitFireMode();
    }

    public void EnterFireMode()
    {
        fireMode = true;
        uiManager?.ShowMessage("Modo Disparar ON");
        uiManager?.SetCombatButtonsVisible(true);
        HighlightAllValidTargets(true);
    }

    public void ExitFireMode()
    {
        fireMode = false;
        hoveredTarget = null;
        uiManager?.HideTooltip();
        uiManager?.ShowMessage("Modo Disparar OFF");
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        uiManager?.SetCombatButtonsVisible(false);
        HighlightAllValidTargets(false);
    }

    void HighlightAllValidTargets(bool active)
    {
        var shooter = ClickToMoveAP.SelectedCharacter?.GetComponent<Combatant>();
        if (shooter == null) return;

        var allTargets = FindObjectsOfType<Combatant>();
        foreach (var target in allTargets)
        {
            if (target.faction == Faction.Enemy && target.health.currentHP > 0)
            {
                if (!active)
                {
                    target.GetComponent<TargetHighlighter>()?.Highlight(Color.clear);
                    continue;
                }

                bool hasLoS = CheckLoS(shooter, target);

                Vector3 origin = shooter.eye != null ? shooter.eye.position : shooter.transform.position;
                Vector3 targetPos = target.targetCenter != null ? target.targetCenter.position : target.transform.position;
                float d = Vector3.Distance(origin, targetPos);
                float maxRange = shooter.weapon != null ? shooter.weapon.maxRange : 20f;
                bool inRange = d <= maxRange;

                if (inRange)
                {
                    Color highlightColor = hasLoS ? Color.yellow : Color.red;
                    target.GetComponent<TargetHighlighter>()?.Highlight(highlightColor);
                }
                else
                {
                    target.GetComponent<TargetHighlighter>()?.Highlight(Color.clear);
                }
            }
        }
    }

    void UpdateReticleAndTooltip()
    {
        if (hoveredTarget == null)
        {
            uiManager?.HideTooltip();
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            return;
        }

        Vector3 origin = currentShooter.eye != null ? currentShooter.eye.position : currentShooter.transform.position;
        Vector3 targetPos = hoveredTarget.targetCenter != null ? hoveredTarget.targetCenter.position : hoveredTarget.transform.position;

        float d = Vector3.Distance(origin, targetPos);
        float maxRange = currentShooter.weapon != null ? currentShooter.weapon.maxRange : 20f;
        bool inRange = d <= maxRange;
        bool hasLoS = CheckLoS(currentShooter, hoveredTarget);

        int apCost = currentShooter.weapon != null ? currentShooter.weapon.apCost : 1;
        bool hasAP = currentShooter.GetComponent<APSystem>()?.HasEnoughAP(apCost) ?? false;

        int hitChance = GetHitChance(currentShooter, d);

        if (inRange && hasLoS && hasAP)
        {
            string tip = $"Hit: {hitChance}% | Damage ≈ {currentShooter.weapon.ExpectedDamage:F1} | {apCost} AP";
            uiManager?.ShowTooltip(tip);
            Cursor.SetCursor(reticleValid, Vector2.one * 8f, CursorMode.Auto);
        }
        else
        {
            string reason = !inRange ? "Fuera de rango" :
                            !hasLoS ? "Sin LoS" : "Sin AP";

            uiManager?.ShowTooltip(reason);

            if (!hasAP) Cursor.SetCursor(reticleNoAP, Vector2.one * 8f, CursorMode.Auto);
            else if (!hasLoS) Cursor.SetCursor(reticleNoLOS, Vector2.one * 8f, CursorMode.Auto);
            else Cursor.SetCursor(reticleOutOfRange, Vector2.one * 8f, CursorMode.Auto);
        }
    }

    public static bool CheckLoS(Combatant shooter, Combatant target)
    {
        Vector3 origin = shooter.eye != null ? shooter.eye.position : shooter.transform.position + Vector3.up * 1f;
        Vector3 targetPos = target.targetCenter != null ? target.targetCenter.position : target.transform.position + Vector3.up * 0.5f;

        float dist = Vector3.Distance(origin, targetPos);

        if (Physics.Raycast(origin, (targetPos - origin).normalized, out RaycastHit hit, dist, Instance.losMask))
        {
            return hit.collider.GetComponentInParent<Combatant>() == target;
        }

        return true;
    }

    /// <summary>
    /// Devuelve porcentaje de impacto según distancia.
    /// </summary>
    public int GetHitChance(Combatant shooter, float distance)
    {
        if (shooter.weapon == null) return 0;

        if (distance > shooter.weapon.longRangeMax) return 0;
        if (distance > shooter.weapon.mediumRangeMax) return shooter.weapon.longRangeHitChance;
        if (distance > shooter.weapon.shortRangeMax) return shooter.weapon.longRangeHitChance; // Ajustado
        return shooter.weapon.shortRangeHitChance;
    }

    bool Roll(float p) => Random.value <= p;

    public void AttemptShoot(Combatant shooter, Combatant target)
    {
        if (target.health.currentHP <= 0) return;
        if (!CheckLoS(shooter, target))
        {
            uiManager?.ShowMessage("Sin Línea de Visión (LoS)");
            return;
        }

        float d = Vector3.Distance(shooter.eye.position, target.targetCenter.position);
        int hitChance = GetHitChance(shooter, d);

        int apCost = shooter.weapon.apCost;
        var ap = shooter.GetComponent<APSystem>();
        if (ap == null || !ap.HasEnoughAP(apCost))
        {
            uiManager?.ShowMessage("AP insuficiente");
            return;
        }

        ap.SpendAP(apCost);
        uiManager?.UpdateAP(ap.CurrentAP, ap.maxAP);
        turnManager?.UpdateUIPlayersList();
    }

    public void EnemyShoot(Combatant shooter, Combatant target)
    {
        if (target.health.currentHP <= 0) return;
        if (!CheckLoS(shooter, target)) return;

        float distance = Vector3.Distance(shooter.eye.position, target.targetCenter.position);
        int hitChance = GetHitChance(shooter, distance);

        bool hit = Random.value <= hitChance / 100f;
        if (hit)
        {
            float damage = Random.Range(shooter.weapon.minDamage, shooter.weapon.maxDamage);
            target.health.ApplyDamage(damage);
        }

        shooter.GetComponent<APSystem>()?.SpendAP(shooter.weapon.apCost);
    }

}

