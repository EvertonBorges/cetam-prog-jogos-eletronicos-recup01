using UnityEngine;

public class Maca : MonoBehaviour
{

    public ControladorMacas controladorUIMacas;
     public AudioClip somColeta;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            controladorUIMacas.AdicionaMaca();

            AudioSource.PlayClipAtPoint(
                somColeta,
                transform.position
            );

            Destroy(gameObject);
        }
    }
    
}
