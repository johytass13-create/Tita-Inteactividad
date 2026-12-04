using UnityEngine;

public class InteractuarObjetos : MonoBehaviour
{
    [SerializeField] private Transform controldorInteractuar;
    [SerializeField] private Vector2 dimensionesCaja;
    [SerializeField] private LayerMask capasInteractuables;
    private void Update()
    {
        if(Input.GetButtonDown("Interactuar"))
        {
            Interactuar();
        }
    }
    private void Interactuar()
    {
       Collider2D[] objetosTocado = Physics2D.OverlapBoxAll(controldorInteractuar.position,dimensionesCaja,0f, capasInteractuables);
        
        foreach(Collider2D objeto in objetosTocado)

        {
            Debug.Log(objeto.name);

            if(objeto.TryGetComponent(out Libro libro))
            {
                libro.Interactuar();
            }

        }

    }

    void OnDrawGizmos()
    {
      Gizmos.color = Color.green;
        Gizmos.DrawWireCube(controldorInteractuar.position, dimensionesCaja);
    }

}
