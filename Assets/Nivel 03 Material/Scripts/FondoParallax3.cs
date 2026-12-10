using System.Collections.Generic;
using UnityEngine;

public class FondoParallax3 : MonoBehaviour
{
    [System.Serializable]
    public class CapaParallax
    {
        public string nombreCapa;
        public Transform capaOriginal;

        [Tooltip("0 = estático con el mundo, 1 = se mueve igual que la cámara. Valores intermedios crean profundidad; > 1 se mueve más rápido que la cámara (ideal para primer plano delante del jugador).")]
        [Range(-1f, 2f)]
        public float factorParallaxX = 0.5f;

        [HideInInspector] public Vector3 posicionInicial;
        [HideInInspector] public float anchoUnidad;
        [HideInInspector] public Transform clonIzquierda;
        [HideInInspector] public Transform clonDerecha;
    }

    [Header("Cámara de Referencia")]
    [Tooltip("Si se deja vacío, usará Camera.main automáticamente.")]
    public Camera camaraObjetivo;

    [Header("Capas del Fondo (Fondo1 más al frente -> Fondo5 más atrás)")]
    public List<CapaParallax> capas = new List<CapaParallax>();

    private Vector3 posicionInicialCamara;
    private bool inicializado = false;

    private void Start()
    {
        if (camaraObjetivo == null)
        {
            camaraObjetivo = Camera.main;
        }

        if (camaraObjetivo == null) return;

        posicionInicialCamara = camaraObjetivo.transform.position;

        for (int i = 0; i < capas.Count; i++)
        {
            CapaParallax capa = capas[i];
            if (capa == null || capa.capaOriginal == null) continue;

            capa.posicionInicial = capa.capaOriginal.position;
            capa.anchoUnidad = CalcularAnchoEnMundo(capa.capaOriginal);

            if (capa.anchoUnidad > 0.001f)
            {
                CrearClonesHorizontales(capa, i);
            }
        }

        inicializado = true;
    }

    private void LateUpdate()
    {
        if (!inicializado) return;

        if (camaraObjetivo == null)
        {
            camaraObjetivo = Camera.main;
            if (camaraObjetivo == null) return;
        }

        float deltaCamaraX = camaraObjetivo.transform.position.x - posicionInicialCamara.x;
        float camX = camaraObjetivo.transform.position.x;

        for (int i = 0; i < capas.Count; i++)
        {
            CapaParallax capa = capas[i];
            if (capa == null || capa.capaOriginal == null) continue;

            float nuevaX = capa.posicionInicial.x + (deltaCamaraX * capa.factorParallaxX);

            if (capa.anchoUnidad > 0.001f)
            {
                // Envuelve en loop infinito hacia adelante y hacia atrás alrededor de la cámara
                float offsetRelativo = camX - nuevaX;
                float ciclos = Mathf.Round(offsetRelativo / capa.anchoUnidad);
                nuevaX += ciclos * capa.anchoUnidad;
            }

            capa.capaOriginal.position = new Vector3(nuevaX, capa.posicionInicial.y, capa.posicionInicial.z);

            if (capa.clonIzquierda != null && capa.clonDerecha != null)
            {
                capa.clonIzquierda.position = new Vector3(nuevaX - capa.anchoUnidad, capa.posicionInicial.y, capa.posicionInicial.z);
                capa.clonDerecha.position = new Vector3(nuevaX + capa.anchoUnidad, capa.posicionInicial.y, capa.posicionInicial.z);
            }
        }
    }

    private float CalcularAnchoEnMundo(Transform objetivo)
    {
        SpriteRenderer sr = objetivo.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            // Usa bounds.size.x que ya contempla el Pixels Per Unit y la Scale actual del objeto
            return sr.bounds.size.x;
        }

        return 0f;
    }

    private void CrearClonesHorizontales(CapaParallax capa, int indice)
    {
        Transform padre = capa.capaOriginal.parent != null ? capa.capaOriginal.parent : transform;

        GameObject goIzq = Instantiate(capa.capaOriginal.gameObject, padre);
        goIzq.name = $"{capa.capaOriginal.name}_LoopIzq_{indice}";
        LimpiarComponentesDuplicados(goIzq);
        capa.clonIzquierda = goIzq.transform;
        capa.clonIzquierda.position = new Vector3(capa.posicionInicial.x - capa.anchoUnidad, capa.posicionInicial.y, capa.posicionInicial.z);

        GameObject goDer = Instantiate(capa.capaOriginal.gameObject, padre);
        goDer.name = $"{capa.capaOriginal.name}_LoopDer_{indice}";
        LimpiarComponentesDuplicados(goDer);
        capa.clonDerecha = goDer.transform;
        capa.clonDerecha.position = new Vector3(capa.posicionInicial.x + capa.anchoUnidad, capa.posicionInicial.y, capa.posicionInicial.z);
    }

    private void LimpiarComponentesDuplicados(GameObject clon)
    {
        // Evita que los clones vuelvan a ejecutar FondoParallax3 o dupliquen scripts auxiliares
        FondoParallax3[] scriptsParallax = clon.GetComponents<FondoParallax3>();
        for (int i = 0; i < scriptsParallax.Length; i++)
        {
            Destroy(scriptsParallax[i]);
        }
    }
}