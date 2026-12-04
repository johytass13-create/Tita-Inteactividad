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
}