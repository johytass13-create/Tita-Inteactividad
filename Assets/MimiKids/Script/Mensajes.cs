using System;
using UnityEngine;

public class Mensajes : MonoBehaviour
{
    public static Action<int> MensajeRecolectado;
    [SerializeField] private int ValorPuntos;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Recolectar();
        }
    }
    private void Recolectar()
    {
        MensajeRecolectado?.Invoke(ValorPuntos);
        Destroy(gameObject);
    }
}

