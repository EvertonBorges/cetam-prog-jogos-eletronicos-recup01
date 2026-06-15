using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorCreditos : MonoBehaviour
{
    public void Botao_Retornar()
    {
        SceneManager.LoadScene("SCN_MenuPrincipal");
    }

}
