using TMPro;
using UnityEngine;

public class Sistemadepuntos : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textoCantidadMensajes;
    [SerializeField] private int cantidadMensajes;

    private void Start()
    {
        ActualizarTexto();
    }
    private void OnEnable()
    {
        Mensajes.MensajeRecolectado += SumarMensajes;
    }
     void OnDisable()
    {
        Mensajes.MensajeRecolectado -= SumarMensajes;
    }

    private void SumarMensajes (int cantidadEntrada)
    {
        cantidadMensajes += cantidadEntrada;
        ActualizarTexto();
    }
    private void ActualizarTexto()

    {
        textoCantidadMensajes.text = cantidadMensajes.ToString();
    }
}