using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;


public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI refs (TextMeshPro)")]
    public TMP_Text turnText;       // Turno actual
    public TMP_Text apText;         // AP actuales
    public TMP_Text messageText;    // Mensaje temporal
    public Button endTurnButton;    // Botón "Fin de turno"
    public TMP_Text playerAPListText; //Lista de personajes y sus AP's

    [Header("Combate UI")]
    public TMP_Text combatTooltipText;   // tooltip de % de impacto
    public RectTransform combatLogContainer; // opcional
    public TMP_Text combatLogText; // una linea que appenda
    public GameObject resultPanel; // panel Victoria/Derrota
    public TMP_Text resultTitleText; // texto de resultado
    public Button restartButton; // Botón Reiniciar
    public Button quitButton; // Botón Salir
    public GameObject shootButton;  // Referencia al GameObject del botón de Disparo
    public GameObject cancelButton; // Referencia al GameObject del botón de Cancelar/Salir

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        Instance = this;
    }

    void Start()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);

        if (combatTooltipText != null)
            combatTooltipText.gameObject.SetActive(false);

        // Aseguramos que la pantalla de resultado esté oculta al inicio
        if (resultPanel != null)
            resultPanel.SetActive(false);
        
        // Inicialmente, aseguramos que los botones de Reiniciar/Salir no estén vacíos.
        if (restartButton != null)
        {
            // Asigna la acción de reiniciar (reemplaza con tu lógica de escena)
            // restartButton.onClick.AddListener(() => UnityEngine.SceneManagement.SceneManager.LoadScene(0));
            Debug.Log("Reiniciar botón configurado. Falta lógica de escena.");
        }
        if (quitButton != null)
        {
            // Asigna la acción de salir (reemplaza con tu lógica de escena)
            // quitButton.onClick.AddListener(() => Application.Quit());
            Debug.Log("Salir botón configurado. Falta lógica de escena.");
        }
    }

    public void UpdateTurnText(string text)
    {
        if (turnText != null) turnText.text = text;
    }

    public void UpdateAPText(int current, int max)
    {
        if (apText != null) apText.text = $"AP: {current}/{max}";
    }

    public void ShowMessage(string msg, float duration = 1.5f)
    {
        if (messageText == null) return;
        StopAllCoroutines();
        StartCoroutine(ShowMessageRoutine(msg, duration));
    }

    IEnumerator ShowMessageRoutine(string msg, float dur)
    {
        messageText.gameObject.SetActive(true);
        messageText.text = msg;
        yield return new WaitForSeconds(dur);
        messageText.gameObject.SetActive(false);
    }

    public void UpdateAP(int currentAP, int maxAP)
    {
        if (apText != null)
            apText.text = $"AP: {currentAP}/{maxAP}";
    }

    public void UpdatePlayerAPList(ClickToMoveAP[] players)
    {
        if (playerAPListText == null) return;

        string text = "";
        foreach (var p in players)
        {
            // Asegúrate de que el personaje esté vivo antes de listar su AP
            var combatant = p.GetComponent<Combatant>();
            if (p.playerAP != null && combatant != null && combatant.health.currentHP > 0)
                text += $"{p.name}: {p.playerAP.CurrentAP} AP\n";
        }
        playerAPListText.text = text;
    }

    // ------ Combat tooltip / log / result UI ------
    public void ShowTooltip(string text)
    {
        if (combatTooltipText == null) return;
        combatTooltipText.text = text;
        combatTooltipText.gameObject.SetActive(true);
    }

    public void HideTooltip()
    {
        if (combatTooltipText == null) return;
        combatTooltipText.gameObject.SetActive(false);
    }

    public void LogCombat(string text)
    {
        if (combatLogText == null) return;
        combatLogText.text = $"{System.DateTime.Now:HH:mm:ss} - {text}\n" + combatLogText.text;
    }

    /// <summary>
    /// Muestra la pantalla de resultado (Victoria o Derrota) y congela el juego.
    /// </summary>
    /// <param name="playerWon">True para Victoria, False para Derrota.</param>
    /// <param name="message">Mensaje adicional (opcional).</param>

    public void ShowResultScreen(bool playerWon, string message = "")
    {
        if (resultPanel == null || resultTitleText == null) return;
        
        resultPanel.SetActive(true);
        resultTitleText.text = playerWon ? "VICTORIA" : "DERROTA";

        // Congelar el juego
        Time.timeScale = 0f;

        // Desactivar botones de combate mientras se ve el resultado
        SetCombatButtonsVisible(false);

        // Opcional: desactivar botones de UI de turno, etc.
        if (endTurnButton != null) endTurnButton.interactable = false;

        if (!string.IsNullOrEmpty(message))
            ShowMessage(message, 3f);
    }

    
    // ** NUEVO: Función para reanudar el juego (llamada por los botones) **
    public void HideResultScreen()
    {
        if (resultPanel != null)
            resultPanel.SetActive(false);
        
        // Reanudar el tiempo
        Time.timeScale = 1f;

        // Reactivar botones
        if (endTurnButton != null) endTurnButton.interactable = true;
    }



    public void SetCombatButtonsVisible(bool visible)
    {
        if (shootButton != null)
            shootButton.SetActive(visible);
        
        if (cancelButton != null)
            cancelButton.SetActive(visible);
    }

    /// <summary>
    /// Reinicia la escena actual
    /// </summary>
    public void RestartScene()
    {
        Time.timeScale = 1f; // Asegurarse de reanudar el tiempo
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// Sale del juego
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
    #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // Para el editor
    #else
            Application.Quit(); // Para build final
    #endif
    }
}