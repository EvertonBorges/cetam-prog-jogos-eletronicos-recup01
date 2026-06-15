using UnityEngine;
using UnityEngine.SceneManagement; // Biblioteca necessária para mudar de cena

public class ControladorCreditos : MonoBehaviour
{
    public void VoltarParaMenu()
    {
        
        SceneManager.LoadScene("SCN_MenuPrincipal"); 
    }
}