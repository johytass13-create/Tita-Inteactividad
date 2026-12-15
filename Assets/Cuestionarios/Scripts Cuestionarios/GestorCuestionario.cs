using UnityEngine;
using UnityEngine.UI;

public class GestorCuestionario : MonoBehaviour
{
    [Header("Referencias de UI (Pregunta 1)")]
    public GameObject pregunta1;           // Arrastra aquí la imagen "Pregunta 1"
    public GameObject botonSubmit;         // Arrastra tu BotonSubmit
    public GameObject bannerIncorrecto;    // Arrastra tu BannerIncorrecto
    public GameObject botonRepetir;        // Arrastra tu botón Repetir

    [Header("Botones de Opciones")]
    public Button[] botonesOpciones;       // Arrastra tus 3 botones de opciones

    [Header("Elementos de Éxito (Acierto)")]
    public GameObject visualCuriquingue;   // Arrastra tu VisualCuriquingue
    public GameObject bannerCorrecto;      // Arrastra tu BannerCorrecto
    public GameObject botonSiguiente;      // Arrastra tu SiguientePregunta

    [Header("Siguiente Sección (UI 2)")]
    public GameObject objetoUI2;           // Arrastra aquí el objeto "UI 2" completo

    [Header("Sprites de Selección")]
    public Sprite spriteNormal;            // El sprite de la bolita vacía
    public Sprite spriteSeleccionado;      // El sprite del visto bueno

    [Header("Efectos de Sonido (Audio)")]
    public AudioSource audioSource;        // Arrastra el AudioSource
    public AudioClip sonidoCorrecto;       // Audio de respuesta correcta
    [Range(0f, 5f)]
    public float volumenSonidoCorrecto = 1f;
    public AudioClip sonidoIncorrecto;     // Audio de respuesta incorrecta
    [Range(0f, 5f)]
    public float volumenSonidoIncorrecto = 1f;
    public AudioClip sonidoClickBotones;   // Audio al pulsar los botones indicados

    private int opcionSeleccionada = -1;   // -1 significa que no hay selección

    void Start()
    {
        // Al iniciar la escena, ocultamos elementos de interacción y éxito
        if (botonSubmit != null) botonSubmit.SetActive(false);
        if (bannerIncorrecto != null) bannerIncorrecto.SetActive(false);
        if (botonRepetir != null) botonRepetir.SetActive(false);

        if (visualCuriquingue != null) visualCuriquingue.SetActive(false);
        if (bannerCorrecto != null) bannerCorrecto.SetActive(false);
        if (botonSiguiente != null) botonSiguiente.SetActive(false);

        // Aseguramos que el UI 2 comience desactivado
        if (objetoUI2 != null) objetoUI2.SetActive(false);
    }

    // Se asigna al evento OnClick de BotonIncorrecto1, BotonCorrecto y BotonIncorrecto 2
    public void ReproducirSonidoClick()
    {
        if (audioSource != null && sonidoClickBotones != null)
        {
            audioSource.PlayOneShot(sonidoClickBotones);
        }
    }

    // Se asigna a cada uno de los 3 botones de opciones
    public void SeleccionarOpcion(int indexOpcion)
    {
        opcionSeleccionada = indexOpcion;
        
        // Actualizamos los sprites visuales de todos los botones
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

        // Hacemos aparecer el botón de submit
        if (botonSubmit != null)
        {
            botonSubmit.SetActive(true);
        }
        
        Debug.Log("Opción seleccionada: " + indexOpcion);
    }

    // Se asigna al BotonSubmit
    public void EvaluarRespuesta(int indiceRespuestaCorrecta)
    {
        // Ocultamos el botón submit al presionarlo
        if (botonSubmit != null) botonSubmit.SetActive(false);

        if (opcionSeleccionada == indiceRespuestaCorrecta)
        {
            Debug.Log("¡Respuesta Correcta!");

            // Reproducimos el sonido de acierto
            if (audioSource != null && sonidoCorrecto != null)
            {
                audioSource.PlayOneShot(sonidoCorrecto, Mathf.Max(0f, volumenSonidoCorrecto));
            }

            // 1. Desactivamos la pregunta 1 y los 3 botones de opciones
            if (pregunta1 != null) pregunta1.SetActive(false);
            foreach (Button btn in botonesOpciones)
            {
                if (btn != null) btn.gameObject.SetActive(false);
            }

            // 2. Activamos los tres elementos de éxito exactos de tu jerarquía
            if (visualCuriquingue != null) visualCuriquingue.SetActive(true);
            if (bannerCorrecto != null) bannerCorrecto.SetActive(true);
            if (botonSiguiente != null) botonSiguiente.SetActive(true);
        }
        else
        {
            Debug.Log("Respuesta Incorrecta. Mostrando banner de error.");

            // Reproducimos el sonido de error
            if (audioSource != null && sonidoIncorrecto != null)
            {
                audioSource.PlayOneShot(sonidoIncorrecto, Mathf.Max(0f, volumenSonidoIncorrecto));
            }
            
            // Mostramos el banner de error y el botón de repetir
            if (bannerIncorrecto != null) bannerIncorrecto.SetActive(true);
            if (botonRepetir != null) botonRepetir.SetActive(true);

            // Desactivamos temporalmente los botones de opciones
            foreach (Button btn in botonesOpciones)
            {
                if (btn != null) btn.interactable = false;
            }
        }
    }

    // Se asigna al botón Repetir
    public void Reintentar()
    {
        // Ocultamos el banner de error y el botón repetir
        if (bannerIncorrecto != null) bannerIncorrecto.SetActive(false);
        if (botonRepetir != null) botonRepetir.SetActive(false);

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
        Debug.Log("Reiniciado para un nuevo intento.");
    }

    // Se asigna al botón SiguientePregunta (del feedback)
    public void IrAUi2()
    {
        // 1. Ocultamos los elementos de éxito de la pregunta 1
        if (visualCuriquingue != null) visualCuriquingue.SetActive(false);
        if (bannerCorrecto != null) bannerCorrecto.SetActive(false);
        if (botonSiguiente != null) botonSiguiente.SetActive(false);

        // 2. Activamos el objeto UI 2 completo
        if (objetoUI2 != null)
        {
            objetoUI2.SetActive(true);
        }

        Debug.Log("Activado UI 2 correctamente.");
    }
}