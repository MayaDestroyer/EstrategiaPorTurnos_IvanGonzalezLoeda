using UnityEngine;

public class ReticleController : MonoBehaviour
{
    public GameObject reticle;

    void Start() 
    {
        if (reticle != null)
            reticle.SetActive(false); // Ocultarla al inicio
    }

    // Llamar al iniciar el modo disparo
    public void ShowReticle()
    {
        if (reticle != null)
            reticle.SetActive(true);
    }

    // Llamar al salir del modo disparo
    public void HideReticle()
    {
        if (reticle != null)
            reticle.SetActive(false);
    }
}
