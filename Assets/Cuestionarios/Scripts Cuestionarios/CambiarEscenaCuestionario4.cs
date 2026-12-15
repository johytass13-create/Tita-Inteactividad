using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscenaCuestionario4 : MonoBehaviour
{
    // Método que se conectará directamente al evento OnClick del botón
    public void IrACuestionario4()
    {
        Debug.Log("Cambiando a la escena: Cuestionario4");
        SceneManager.LoadScene("Cuestionario4");
    }

    // Se asigna al evento OnClick del botón Siguiente Actividad para ir a Nivel3Chuzalongo
    public void SiguienteActividad()
    {
        Debug.Log("Cambiando a la escena: Nivel3Chuzalongo");
        SceneManager.LoadScene("Nivel3Chuzalongo");
    }
}