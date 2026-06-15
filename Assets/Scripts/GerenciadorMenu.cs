using UnityEngine;
using UnityEngine.SceneManagement; // Linha obrigatória para poder mexer com trocas de cena

public class GerenciadorMenu : MonoBehaviour
{
    // Função pública para que o botão consiga enxergá-la
    public void VoltarParaOMenu()
    {
        // Certifique-se de que o nome entre aspas seja EXATAMENTE o nome da sua cena de menu
        SceneManager.LoadScene("SCN_MenuPrincipal");
    }
}
