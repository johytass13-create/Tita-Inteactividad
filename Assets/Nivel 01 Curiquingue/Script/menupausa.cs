using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class menupausa : MonoBehaviour
{
    [SerializeField] private GameObject botonPausa;
    [SerializeField] private GameObject menuPausa;
    [SerializeField] private GameObject instructionPanel;

    [Header("Audio botón Comenzar")]
    [SerializeField] private AudioClip sonidoBotonComenzar;
    [Range(0f, 1f)]
    [SerializeField] private float volumenBotonComenzar = 1f;

    private bool juegoPausado = false;
    private bool enInstrucciones = true;

    private void Start()
    {
        if (instructionPanel != null)
        {
            enInstrucciones = true;
            instructionPanel.SetActive(true);
            Time.timeScale = 0f;
            if (botonPausa != null) botonPausa.SetActive(false);
        }
        else
        {
            enInstrucciones = false;
            Time.timeScale = 1f;
        }
    }

    private void Update()
    {
        if (enInstrucciones) return; // Evita pausar con Escape antes de dar clic a Jugar

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
            {
                Reanudar();
            }
            else
            {
                Pausa();
            }
        }
    }

    public void ReproducirSonidoBotonComenzar()
    {
        if (sonidoBotonComenzar == null) return;

        Vector3 posicionAudio = Camera.main != null ? Camera.main.transform.position : transform.position;
        AudioSource.PlayClipAtPoint(sonidoBotonComenzar, posicionAudio, volumenBotonComenzar);
    }

    public void EmpezarNivel()
    {
        ReproducirSonidoBotonComenzar();
        enInstrucciones = false;
        juegoPausado = false;
        Time.timeScale = 1f;
        if (instructionPanel != null) instructionPanel.SetActive(false);
        if (botonPausa != null) botonPausa.SetActive(true);
    }

    public void Pausa()
    {
        juegoPausado = true;
        Time.timeScale = 0f;
        botonPausa.SetActive(false);
        menuPausa.SetActive(true);
    }

    public void Reanudar()
    {
        juegoPausado = false;
        Time.timeScale = 1f;
        botonPausa.SetActive(true);
        menuPausa.SetActive(false);
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Cerrar()
    {
        Debug.Log("Cerrando juego");
        Application.Quit();
    }
}