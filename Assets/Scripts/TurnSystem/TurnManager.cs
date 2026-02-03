using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public enum TurnState { PlayerTurn, EnemyTurn }

public class TurnManager : MonoBehaviour
{
    [Header("Turn settings")]
    public float enemyPlaceholderDelay = 1f;

    [Header("Refs")]
    public List<Combatant> enemyList; // Asignar o llenar en Start
    public UIManager uiManager;

    [Header("Players")]
    public List<ClickToMoveAP> playerList; // Lista de todos los personajes jugables

    [HideInInspector]
    public TurnState CurrentTurn { get; private set; } = TurnState.PlayerTurn;


    public float movementAPCostPerMeter = 1f;

    void Start()
    {
        if (uiManager == null) Debug.LogError("TurnManager: falta referencia a UIManager");
        if (playerList == null || playerList.Count == 0) Debug.LogError("TurnManager: falta asignar la lista de jugadores");

        // Llenar listas automáticamente si no se asignaron
        if (enemyList == null || enemyList.Count == 0)
        {
            var all = FindObjectsOfType<Combatant>();
            enemyList = new List<Combatant>();
            foreach (var c in all) if (c.faction == Faction.Enemy) enemyList.Add(c);
        }

        StartPlayerTurn();
    }

    // --- Inicio turno jugador ---
    void StartPlayerTurn()
    {
        CurrentTurn = TurnState.PlayerTurn;

        foreach (ClickToMoveAP player in playerList)
        {
            if (player.playerAP != null)
            {
                player.playerAP.ResetAP();
                if (player.uiManager != null)
                    player.uiManager.UpdateAPText(player.playerAP.CurrentAP, player.playerAP.MaxAP);
            }
        }

        if (uiManager != null)
        {
            uiManager.UpdateTurnText("Turno: Jugador");
            uiManager.ShowMessage("Turno del jugador");
        }

        var allPlayers = FindObjectsOfType<ClickToMoveAP>();
        uiManager?.UpdatePlayerAPList(allPlayers);
    }

    // --- Fin turno jugador (solo con botón o tecla) ---
    public void EndPlayerTurn()
    {
        if (CurrentTurn != TurnState.PlayerTurn) return;
        StartCoroutine(EnemyTurnRoutine());
    }

    // --- Turno IA placeholder ---
    IEnumerator EnemyTurnRoutine()
    {
        CurrentTurn = TurnState.EnemyTurn;

        if (uiManager != null)
        {
            uiManager.UpdateTurnText("Turno: IA");
            uiManager.ShowMessage("Turno de IA");
        }

        yield return new WaitForSeconds(enemyPlaceholderDelay);

        // TODO: agregar IA aquí en el futuro

        StartPlayerTurn();
    }

    // --- Comprobación de victoria/derrota ---
    public void CheckVictoryDefeat()
    {
        // Victory: no quedan enemigos vivos
        bool anyEnemyAlive = false;
        foreach (var e in FindObjectsOfType<Combatant>())
        {
            if (e.faction == Faction.Enemy && e.health.currentHP > 0)
            {
                anyEnemyAlive = true;
                break;
            }
        }
        if (!anyEnemyAlive)
        {
            uiManager?.ShowResultScreen(true, "Todos los enemigos eliminados");
            return;
        }

        // Defeat: todos los jugadores muertos
        bool anyPlayerAlive = false;
        foreach (var p in FindObjectsOfType<Combatant>())
        {
            if (p.faction == Faction.Player && p.health.currentHP > 0)
            {
                anyPlayerAlive = true;
                break;
            }
        }
        if (!anyPlayerAlive)
        {
            uiManager?.ShowResultScreen(false, "Tus unidades han sido eliminadas");
        }
    }

    public void UpdateUIPlayersList()
    {
        var allPlayers = FindObjectsOfType<ClickToMoveAP>();
        uiManager?.UpdatePlayerAPList(allPlayers);
    }

    public ClickToMoveAP[] GetPlayerCharacters()
    {
        return FindObjectsOfType<ClickToMoveAP>();
    }

    // --- Inicio turno IA ---
    IEnumerator EnemyTurnCoroutine()
    {
        CurrentTurn = TurnState.EnemyTurn;
        uiManager?.UpdateTurnText("Turno Enemigo");

        // Obtener solo enemigos vivos
        var activeEnemies = enemyList.Where(e => e.health.currentHP > 0).ToList();

        foreach (var enemy in activeEnemies)
        {
            // El agente NavMesh debe estar reactivado y la unidad no debe estar muerta
            if (enemy.health.currentHP <= 0) continue;

            // Intentar obtener el script de IA específico
            var enemyAI = enemy.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                // Ejecutar la corrutina de la IA
                yield return StartCoroutine(enemyAI.ExecuteTurn());
                // Pausa entre turnos de enemigos
                yield return new WaitForSeconds(enemyPlaceholderDelay);
            }
            else
            {
                // Placeholder: si no tiene IA, simplemente espera y resetea AP
                enemy.GetComponent<APSystem>()?.ResetAP();
                yield return new WaitForSeconds(enemyPlaceholderDelay);
            }

            // Chequeo de victoria/derrota después de cada acción importante (opcional, pero útil)
            CheckVictoryDefeat();
            if (CurrentTurn != TurnState.EnemyTurn) break; // Si la misión terminó, salir
        }

        // Una vez que todos los enemigos hayan actuado
        if (CurrentTurn == TurnState.EnemyTurn)
        {
            StartPlayerTurn();
        }
    }

    /// <summary>
    /// Llamado por la IA para indicar que terminó su turno
    /// </summary>
    public void EndEnemyTurn()
    {
        // Si estás usando la corrutina EnemyTurnCoroutine
        // simplemente avanzará al siguiente enemigo
        StopAllCoroutines(); // Detener cualquier rutina en ejecución (opcional según tu lógica)
        StartCoroutine(EnemyTurnCoroutine());
    }

}
