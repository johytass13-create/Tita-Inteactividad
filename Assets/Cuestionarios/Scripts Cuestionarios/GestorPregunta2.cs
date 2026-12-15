using UnityEngine;
using UnityEngine.UI;

public class GestorPregunta2 : MonoBehaviour
{
    [Header("Referencias de UI (Pregunta 2)")]
    public GameObject pregunta2;           // Arrastra aquí la imagen "Pregunta 2" dentro de UI 2
    public GameObject botonSubmit2;         // Arrastra el BotonSubmit2 dentro de UI 2
    public GameObject bannerIncorrecto2;    // Arrastra el BannerIncorrecto2 dentro de UI 2
    public GameObject botonRepetir2;        // Arrastra el botón Repetir2 dentro de UI 2

    [Header("Botones de Opciones")]
    public Button[] botonesOpciones;       // Arrastra los 3 botones: Boton2Incorrecto1, Boton2Incorrecto2, BotonCorrecto2

    [Header("Elementos de Éxito (Acierto P2)")]
    public GameObject visualCuriquingue2;   // Arrastra tu VisualCuriquingue2
    public GameObject bannerCorrecto2;      // Arrastra tu BannerCorrecto2
    public GameObject botonSiguiente2;      // Arrastra tu SiguientePregunta2

    [Header("Siguiente Sección (UI 3)")]
    public GameObject objetoUI3;           // Arrastra aquí el objeto "UI 3" completo de tu jerarquía

    [Header("Sprites de Selección")]
    public Sprite spriteNormal;            // El sprite de la bolita vacía
    public Sprite spriteSeleccionado;      // El sprite del visto bueno

    [Header("Efectos de Sonido (Audio)")]
    public AudioSource audioSource;        // Arrastra el AudioSource
    public AudioClip sonidoCorrecto;       // Audio de respuesta correcta para P2
    [Range(0f, 5f)]
    public float volumenSonidoCorrecto = 1f;
    public AudioClip sonidoIncorrecto;     // Audio de respuesta incorrecta para P2
    [Range(0f, 5f)]
    public float volumenSonidoIncorrecto = 1f;

    private int opcionSeleccionada = -1;   // -1 significa que no hay selección

    void Start()
    {
        // Al iniciar la pregunta 2, ocultamos elementos de control y de éxito
        if (botonSubmit2 != null) botonSubmit2.SetActive(false);
        if (bannerIncorrecto2 != null) bannerIncorrecto2.SetActive(false);
        if (botonRepetir2 != null) botonRepetir2.SetActive(false);

        if (visualCuriquingue2 != null) visualCuriquingue2.SetActive(false);
        if (bannerCorrecto2 != null) bannerCorrecto2.SetActive(false);
        if (botonSiguiente2 != null) botonSiguiente2.SetActive(false);

        // Aseguramos que el UI 3 comience desactivado al iniciar la escena
        if (objetoUI3 != null) objetoUI3.SetActive(false);
    }

    // Se asigna a cada uno de los 3 botones de opciones de la pregunta 2
    public void SeleccionarOpcion(int indexOpcion)
    {
        opcionSeleccionada = indexOpcion;
        
        // Actualizamos los sprites visuales de los botones de la pregunta 2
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

        // Hacemos aparecer el botón de submit de la pregunta 2
        if (botonSubmit2 != null)
        {
            botonSubmit2.SetActive(true);
        }
        
        Debug.Log("Opción seleccionada (P2): " + indexOpcion);
    }

    // Se asigna al BotonSubmit2 de la pregunta 2
    public void EvaluarRespuesta(int indiceRespuestaCorrecta)
    {
        // Ocultamos el botón submit al presionarlo
        if (botonSubmit2 != null) botonSubmit2.SetActive(false);

        if (opcionSeleccionada == indiceRespuestaCorrecta)
        {
            Debug.Log("¡Respuesta Correcta en P2!");

            // Reproducimos el sonido de acierto
            if (audioSource != null && sonidoCorrecto != null)
            {
                audioSource.PlayOneShot(sonidoCorrecto, Mathf.Max(0f, volumenSonidoCorrecto));
            }

            // 1. Ocultamos la Pregunta 2 y sus 3 botones de opciones
            if (pregunta2 != null) pregunta2.SetActive(false);
            foreach (Button btn in botonesOpciones)
            {
                if (btn != null) btn.gameObject.SetActive(false);
            }

            // 2. Mostramos los tres elementos de éxito (VisualCuriquingue2, BannerCorrecto2, SiguientePregunta2)
            if (visualCuriquingue2 != null) visualCuriquingue2.SetActive(true);
            if (bannerCorrecto2 != null) bannerCorrecto2.SetActive(true);
            if (botonSiguiente2 != null) botonSiguiente2.SetActive(true);
        }
        else
        {
            Debug.Log("Respuesta Incorrecta en P2. Mostrando banner.");

            // Reproducimos el sonido de error
            if (audioSource != null && sonidoIncorrecto != null)
            {
                audioSource.PlayOneShot(sonidoIncorrecto, Mathf.Max(0f, volumenSonidoIncorrecto));
            }
            
            // Mostramos el banner de error y el botón repetir actualizados
            if (bannerIncorrecto2 != null) bannerIncorrecto2.SetActive(true);
            if (botonRepetir2 != null) botonRepetir2.SetActive(true);

            // Desactivamos temporalmente los botones para que no se puedan cambiar
            foreach (Button btn in botonesOpciones)
            {
                if (btn != null) btn.interactable = false;
            }
        }
    }

    // Se asigna al botón Repetir2 de la pregunta 2
    public void Reintentar()
    {
        // Ocultamos el banner y el botón repetir actualizados
        if (bannerIncorrecto2 != null) bannerIncorrecto2.SetActive(false);
        if (botonRepetir2 != null) botonRepetir2.SetActive(false);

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
        Debug.Log("Reiniciado para un nuevo intento en P2.");
    }

    // Se asigna al botón SiguientePregunta2 (del feedback de la pregunta 2)
    public void IrAUi3()
    {
        // 1. Ocultamos los elementos de éxito de la pregunta 2
        if (visualCuriquingue2 != null) visualCuriquingue2.SetActive(false);
        if (bannerCorrecto2 != null) bannerCorrecto2.SetActive(false);
        if (botonSiguiente2 != null) botonSiguiente2.SetActive(false);

        // 2. Activamos el objeto UI 3 completo con todos sus elementos adentro (Fondo, Pregunta 3, Botones)
        if (objetoUI3 != null)
        {
            objetoUI3.SetActive(true);
        }

        Debug.Log("Activado UI 3 correctamente.");
    }
}