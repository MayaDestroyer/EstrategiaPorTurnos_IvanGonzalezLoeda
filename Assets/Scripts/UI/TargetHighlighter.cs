using UnityEngine;

public class TargetHighlighter : MonoBehaviour
{
    // Asigna el componente que controla el contorno visual de la unidad (Outline, Renderer, etc.)
    // Asumiremos que estás usando un Renderer simple para cambiar el material o que tienes un componente Outline.
    // Para simplificar, usaremos un Renderer y un material base.
    [Header("Visual References")]
    public Renderer targetRenderer; // Asigna la malla principal del enemigo
    private Material defaultMaterial; // Para guardar el material original

    void Start()
    {
        if (targetRenderer != null)
        {
            defaultMaterial = targetRenderer.material;
        }
    }

    /// <summary>
    /// Cambia el color del resaltado. Usa Color.clear o Color(0,0,0,0) para apagarlo.
    /// </summary>
    /// <param name="color">Color a usar para el resaltado.</param>
    public void Highlight(Color color)
    {
        if (targetRenderer == null) return;

        if (color == Color.clear)
        {
            // Apagar resaltado, restaurar material original
            targetRenderer.material = defaultMaterial;
        }
        else
        {
            // Crear un material temporal para el resaltado
            // En Unity REAL, usarías un shader de Outline o un material que sepa manejar el resaltado.
            // Aquí, simplificaremos cambiando el color del material.
            targetRenderer.material.color = color;
        }
    }
}