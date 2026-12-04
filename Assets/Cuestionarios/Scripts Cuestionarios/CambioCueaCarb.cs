using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioCueaCarb : MonoBehaviour
{
    public void IrANivel2Carbunclo()
    {
        SceneManager.LoadScene("Nivel2Carbunclo");
        Debug.Log("Cambiando a la escena: Nivel2Carbunclo");
    }
}