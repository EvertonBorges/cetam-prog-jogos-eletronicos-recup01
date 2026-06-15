using UnityEngine;

public class Maca : MonoBehaviour
{
    private ControladorMacas controladorUIMacas;

    private void Start()
    {
        controladorUIMacas = FindFirstObjectByType<ControladorMacas>();

    Debug.Log("Controlador encontrado? " + (controladorUIMacas != null));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            controladorUIMacas.AdicionaMaca();
            Destroy(gameObject);
        }
    }
}