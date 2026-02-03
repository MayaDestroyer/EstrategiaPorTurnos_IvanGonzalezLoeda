using UnityEngine;

public class PlayerSelector : MonoBehaviour
{
    [Header("Refs")]
    public TurnManager turnManager;
    public UIManager uiManager;

    private ClickToMoveAP selectedPlayer;

    void Update()
    {
        if (turnManager == null || turnManager.CurrentTurn != TurnState.PlayerTurn)
            return;

        // --- Selección o movimiento ---
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                // Si clicamos un jugador
                ClickToMoveAP clickedPlayer = hit.collider.GetComponent<ClickToMoveAP>();
                if (clickedPlayer != null)
                {
                    SelectPlayer(clickedPlayer);
                    return;
                }

                // Si ya hay un jugador seleccionado y no se está moviendo
                if (selectedPlayer != null && !selectedPlayer.isMoving)
                {
                    selectedPlayer.TryMoveTo(hit.point);
                }
            }
        }

        // --- Fin de turno con espacio ---
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (turnManager != null)
                turnManager.EndPlayerTurn();
        }
    }

    void SelectPlayer(ClickToMoveAP player)
    {
        if (player == null) return;

        // Guardar el nuevo seleccionado
        selectedPlayer = player;

        // Actualizar UI
        if (uiManager != null)
        {
            uiManager.ShowMessage($"Seleccionado: {player.name}");
            uiManager.UpdateAPText(player.playerAP.CurrentAP, player.playerAP.maxAP);

            // Actualizar lista de AP de todos los personajes
            var allPlayers = FindObjectsOfType<ClickToMoveAP>();
            uiManager.UpdatePlayerAPList(allPlayers);
        }
    }
}
