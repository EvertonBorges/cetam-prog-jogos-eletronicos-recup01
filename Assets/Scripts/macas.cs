using UnityEngine;

public class Maca : MonoBehaviour
{

    public ControladorMaca controladorUIMacas;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            controladorUIMacas.MacasColetada();
            Destroy(gameObject);
        }
    }
    
}
