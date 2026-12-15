using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerMenu : MonoBehaviour
{
    [Header("Escenas Configurables desde el Inspector")]
    // Escribe aquí el nombre de la escena a la que llevará BotonNivel1 (por ejemplo: Cuestionario2)
    public string nombreEscenaBotonNivel1 = "Cuestionario2";

    // Escribe aquí el nombre de la escena a la que llevará BotonNivel2 (por ejemplo: Cuestionario3)
    public string nombreEscenaBotonNivel2 = "Cuestionario3";

    // Escribe aquí el nombre de la escena a la que llevará BotonNivel3 (por ejemplo: Cuestionario4)
    public string nombreEscenaBotonNivel3 = "Cuestionario4";

    // Función para BotonJugar (dentro del Canvas del menú principal):
    // Siempre salta a la siguiente escena en el Build Profile (índice actual + 1 -> índice 1 si Menuinicial es 0)
    public void BotonJugar()
    {
        // Asegura que el tiempo esté corriendo normal antes de cambiar de escena
        Time.timeScale = 1f;

        // Toma el índice de la escena actual y le suma 1 para ir a la siguiente escena del Build Profile
        int indiceSiguienteEscena = SceneManager.GetActiveScene().buildIndex + 1;

        // Si en algún momento quieres forzar siempre el índice 1, puedes cambiar la línea de arriba por: int indiceSiguienteEscena = 1;
        if (indiceSiguienteEscena >= 0 && indiceSiguienteEscena < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(indiceSiguienteEscena);
        }
        else
        {
            Debug.LogWarning("SceneManagerMenu: No hay una escena en el índice " + indiceSiguienteEscena + " dentro del Build Profile.");
        }
    }

    // Función para BotonNivel1: carga la escena escrita en "Nombre Escena Boton Nivel 1"
    public void BotonNivel1()
    {
        Time.timeScale = 1f;
        CargarEscenaPorNombre(nombreEscenaBotonNivel1, "BotonNivel1");
    }

    // Función para BotonNivel2: carga la escena escrita en "Nombre Escena Boton Nivel 2"
    public void BotonNivel2()
    {
        Time.timeScale = 1f;
        CargarEscenaPorNombre(nombreEscenaBotonNivel2, "BotonNivel2");
    }

    // Función para BotonNivel3: carga la escena escrita en "Nombre Escena Boton Nivel 3"
    public void BotonNivel3()
    {
        Time.timeScale = 1f;
        CargarEscenaPorNombre(nombreEscenaBotonNivel3, "BotonNivel3");
    }

    // Función auxiliar que valida que el nombre no esté vacío antes de cargar la escena
    private void CargarEscenaPorNombre(string nombreEscena, string origenBoton)
    {
        if (!string.IsNullOrWhiteSpace(nombreEscena))
        {
            SceneManager.LoadScene(nombreEscena);
        }
        else
        {
            Debug.LogWarning("SceneManagerMenu: El nombre de escena para " + origenBoton + " está vacío.");
        }
    }
}