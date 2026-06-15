using UnityEngine;
using UnityEngine.SceneManagement;

public class BotaoRetornar : MonoBehaviour
{
    public void VoltarMenu()
    {
        SceneManager.LoadScene("SCN_MenuPrincipal");
    }
}