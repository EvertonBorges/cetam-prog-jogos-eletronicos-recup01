using UnityEngine;
using TMPro; // Para TextMeshPro

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    // Arraste o seu objeto de texto da Hierarchy para cá no Inspector
    public TextMeshProUGUI textoContadorMacas; 
    
    private int quantidadeMacas = 0;

    private void Awake()
    {
        // Cria a ponte para o jogador conseguir conversar com este script
        if (instancia == null)
        {
            instancia = this;
        }
    }

    public void AdicionarMaca()
    {
        quantidadeMacas++;
        
        // Atualiza o texto na tela de forma segura
        if (textoContadorMacas != null)
        {
            textoContadorMacas.text = "X " + quantidadeMacas.ToString();
        }
    }
}