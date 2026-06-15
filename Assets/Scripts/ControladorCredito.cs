using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;


public class ControladorCredito : MonoBehaviour
{
    public void BTN_Voltar()
    {
        SceneManager.LoadScene("SCN_MenuPrincipal");
    }
}
