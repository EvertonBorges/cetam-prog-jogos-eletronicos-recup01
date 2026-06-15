using UnityEngine;

public class Maca : MonoBehaviour
{
    public Controladormaca controladorUIMaca; 
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            controladorUIMaca.MacaColetada();
            Destroy(gameObject);        
        }   
    }
}