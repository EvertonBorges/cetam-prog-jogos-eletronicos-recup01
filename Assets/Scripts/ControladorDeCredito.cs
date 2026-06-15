using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorDeCredito : MonoBehaviour
{
    public void BTN_voltar()
    {
        SceneManager.LoadScene("SCN_MenuPrincipal");
    }

}
