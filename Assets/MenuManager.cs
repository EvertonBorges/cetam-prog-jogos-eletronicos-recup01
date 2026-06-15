using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void VoltarParaMenu()
    {
        // ATENÇÃO: Substitua "MenuPrincipal" pelo nome exato da sua cena de menu!
        SceneManager.LoadScene("MenuPrincipal"); 
    }
}
