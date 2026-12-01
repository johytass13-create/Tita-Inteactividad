using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoopingBackground : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float backgroundSpeed = 0.1f;
    public Renderer backgroundRenderer;

    void Start()
    {
        // Si no asignaste el Renderer en el Inspector, lo busca automáticamente en este objeto
        if (backgroundRenderer == null)
        {
            backgroundRenderer = GetComponent<Renderer>();
        }
    }

    void Update()
    {
        if (backgroundRenderer != null)
        {
            // Usamos Time.time para un movimiento continuo, suave y sin errores acumulativos
            float offset = Time.time * backgroundSpeed;
            backgroundRenderer.material.mainTextureOffset = new Vector2(offset, 0f);
        }
    }
}