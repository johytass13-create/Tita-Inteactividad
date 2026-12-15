using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Importante para manejar escenas

public class GestorPregunta3 : MonoBehaviour
{
    [Header("Referencias de UI (Pregunta 3)")]
    public GameObject pregunta3;           // Arrastra la imagen "Pregunta 3"
    public GameObject botonSubmit3;         // Arrastra "BotonSubmit3"
    public GameObject bannerIncorrecto3;    // Arrastra "BannerIncorrecto3"
    public GameObject botonRepetir3;        // Arrastra "Repetir3"

    [Header("Botones de Opciones")]
    public Button[] botonesOpciones;       // Arrastra los 3 botones en orden

    [Header("Elementos de Éxito (Acierto P3)")]
    public GameObject visualCuriquingue3;   // Arrastra "VisualCuriquingue3"
    public GameObject bannerCorrecto3;      // Arrastra "BannerCorrecto3"
    public GameObject botonSiguienteActividad; // Arrastra "SiguienteActividad"

    [Header("Sprites de Selección")]
    public Sprite spriteNormal;            // Sprite de la bolita vacía
    public Sprite spriteSeleccionado;      // Sprite del visto bueno

    [Header("Efectos de Sonido (Audio)")]
    public AudioSource audioSource;        // Arrastra el AudioSource
    public AudioClip sonidoCorrecto;       // Audio de respuesta correcta para P3
    [Range(0f, 5f)]
    public float volumenSonidoCorrecto = 1f;
    public AudioClip sonidoIncorrecto;     // Audio de respuesta incorrecta para P3
    [Range(0f, 5f)]
    public float volumenSonidoIncorrecto = 1f;

    private int opcionSeleccionada = -1;   // -1 significa que no hay selección

    void Start()
    {
        // Al iniciar la pregunta 3, ocultamos los elementos de control y de éxito
        if (botonSubmit3 != null) botonSubmit3.SetActive(false);
        if (bannerIncorrecto3 != null) bannerIncorrecto3.SetActive(false);
        if (botonRepetir3 != null) botonRepetir3.SetActive(false);

        if (visualCuriquingue3 != null) visualCuriquingue3.SetActive(false);
        if (bannerCorrecto3 != null) bannerCorrecto3.SetActive(false);
        if (botonSiguienteActividad != null) botonSiguienteActividad.SetActive(false);
    }

    // Se asigna a cada uno de los 3 botones de opciones de la pregunta 3
    public void SeleccionarOpcion(int indexOpcion)
    {
        opcionSeleccionada = indexOpcion;
        
        // Actualizamos los sprites visuales de los botones
        for (int i = 0; i < botonesOpciones.Length; i++)
        {
            Image imagenBoton = botonesOpciones[i].GetComponent<Image>();
            if (imagenBoton != null)
            {
                if (i == opcionSeleccionada)
                {
                    imagenBoton.sprite = spriteSeleccionado;
                }
                else
                {
                    imagenBoton.sprite = spriteNormal;
                }
            }
        }

        // Hacemos aparecer el botón de submit de la pregunta 3
        if (botonSubmit3 != null)
        {
            botonSubmit3.SetActive(true);
        }
        
        Debug.Log("Opción seleccionada (P3): " + indexOpcion);
    }

    // Se asigna al BotonSubmit3
    public void EvaluarRespuesta(int indiceRespuestaCorrecta)
    {
        // Ocultamos el botón submit al presionarlo
        if (botonSubmit3 != null) botonSubmit3.SetActive(false);

        if (opcionSeleccionada == indiceRespuestaCorrecta)
        {
            Debug.Log("¡Respuesta Correcta en P3!");

            // Reproducimos el sonido de acierto
            if (audioSource != null && sonidoCorrecto != null)
            {
                audioSource.PlayOneShot(sonidoCorrecto, Mathf.Max(0f, volumenSonidoCorrecto));
            }

            // 1. Ocultamos la Pregunta 3 y sus 3 botones de opciones
            if (pregunta3 != null) pregunta3.SetActive(false);
            foreach (Button btn in botonesOpciones)
            {
                if (btn != null) btn.gameObject.SetActive(false);
            }

            // 2. Mostramos los elementos de éxito
            if (visualCuriquingue3 != null) visualCuriquingue3.SetActive(true);
            if (bannerCorrecto3 != null) bannerCorrecto3.SetActive(true);
            if (botonSiguienteActividad != null) botonSiguienteActividad.SetActive(true);
        }
        else
        {
            Debug.Log("Respuesta Incorrecta en P3. Mostrando banner.");

            // Reproducimos el sonido de error
            if (audioSource != null && sonidoIncorrecto != null)
            {
                audioSource.PlayOneShot(sonidoIncorrecto, Mathf.Max(0f, volumenSonidoIncorrecto));
            }
            
            // Mostramos el banner de error y el botón repetir
            if (bannerIncorrecto3 != null) bannerIncorrecto3.SetActive(true);
            if (botonRepetir3 != null) botonRepetir3.SetActive(true);

            // Desactivamos temporalmente los botones de opciones
            foreach (Button btn in botonesOpciones)
            {
                if (btn != null) btn.interactable = false;
            }
        }
    }

    // Se asigna al botón Repetir3
    public void Reintentar()
    {
        // Ocultamos el banner y el botón repetir
        if (bannerIncorrecto3 != null) bannerIncorrecto3.SetActive(false);
        if (botonRepetir3 != null) botonRepetir3.SetActive(false);

        // Reactivamos los botones y restauramos sus sprites a normal
        foreach (Button btn in botonesOpciones)
        {
            if (btn != null)
            {
                btn.interactable = true;
                Image imagenBoton = btn.GetComponent<Image>();
                if (imagenBoton != null && spriteNormal != null)
                {
                    imagenBoton.sprite = spriteNormal;
                }
            }
        }

        opcionSeleccionada = -1;
        Debug.Log("Reiniciado para un nuevo intento en P3.");
    }

    // Se asigna al botón SiguienteActividad (Cambia a la escena Cuestionario3)
    public void CambiarAEscenaNivel1Curiquingue()
    {
        SceneManager.LoadScene("Nivel 1 Curiquingue");
        Debug.Log("Cambiando a la escena: Nivel 1 Curiquingue");
    }
}