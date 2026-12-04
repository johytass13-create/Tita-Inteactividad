using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioCueaCuri : MonoBehaviour
{
    public void IrANivel1Curiquingue()
    {
        SceneManager.LoadScene("Nivel1Curiquingue");
        Debug.Log("Cambiando a la escena: Nivel1Curiquingue");
    }
}