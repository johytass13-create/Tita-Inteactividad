using UnityEngine;

public class MovimientoNubes : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad = 1.5f;
    public float distanciaReinicio = 20f; // Ajusta este valor según el ancho de tus nubes
    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        // Mueve el objeto contenedor (y todas las nubes hijas) hacia la izquierda
        transform.Translate(Vector3.left * velocidad * Time.deltaTime);

        // Si se desplaza la distancia establecida, regresa al inicio para crear el bucle
        if (transform.position.x <= posicionInicial.x - distanciaReinicio)
        {
            transform.position = posicionInicial;
        }
    }
}

