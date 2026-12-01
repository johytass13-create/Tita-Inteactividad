using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player2 : MonoBehaviour
{
    

    public GameObject instructionPanel;
    public GameObject winPanel;
    public GameObject restartPanel;

    [Header("Sistema de Vidas Visuales")]
    public GameObject[] arrayVidas; // Arrastra aquí Vida1, Vida2, Vida3, Vida4 y Vida5 desde la Jerarquía

    private bool juegoIniciado = false;
    private bool estaMuerto = false;

    void Start()
    {
        

        if (winPanel != null) winPanel.SetActive(false);
        if (restartPanel != null) restartPanel.SetActive(false);

        if (instructionPanel != null)
        {
            instructionPanel.SetActive(true);
            Time.timeScale = 0f; // Pausa el juego al arrancar
            juegoIniciado = false;
        }
        else
        {
            Time.timeScale = 1f;
            juegoIniciado = true;
        }
    }

    void Update()
    {
        if (restartPanel != null && restartPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ReiniciarNivel();
            }
            return; // Detiene el resto del Update si ya estamos muertos/en pausa
        }

        if (!juegoIniciado || estaMuerto) return;

        float directionY = Input.GetAxisRaw("Vertical");
        float directionX = Input.GetAxisRaw("Horizontal");
        
    }

    
    public void ComenzarJuego()
    {
       
        StartCoroutine(EsperarYComenzar());
    }

    IEnumerator EsperarYComenzar()
    {
        yield return new WaitForSecondsRealtime(0.15f);

        if (instructionPanel != null)
        {
            instructionPanel.SetActive(false);
        }

        Time.timeScale = 1f;
        juegoIniciado = true;
    }


    IEnumerator EsperarAnimacionMuerte()
    {
        yield return new WaitForSeconds(1f);
        PerderJuego();
    }

    void GanarJuego()
    {
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f; // Pausa el juego
    }

    void PerderJuego()
    {
        if (restartPanel != null) restartPanel.SetActive(true);
        Time.timeScale = 0f; // Pausa el juego
    }

    public void ReiniciarNivel()
    {
        
        StartCoroutine(EsperarYReiniciar());
    }

    IEnumerator EsperarYReiniciar()
    {
        yield return new WaitForSecondsRealtime(0.2f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrMenuPrincipal()
    {
       
        StartCoroutine(EsperarYCambiarMenu());
    }

    IEnumerator EsperarYCambiarMenu()
    {
        yield return new WaitForSecondsRealtime(0.2f);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menuinicial");
    }

   


    IEnumerator EsperarYCambiarANivel2()
    {
        yield return new WaitForSecondsRealtime(0.15f);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel 5");
    }
}
