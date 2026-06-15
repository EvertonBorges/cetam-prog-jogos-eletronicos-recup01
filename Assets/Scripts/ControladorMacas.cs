using TMPro;
using UnityEngine;

public class ControladorMacas : MonoBehaviour
{
    public TextMeshProUGUI texto;
    private int Macas = 0;

    void Start()
    {
        
        texto = GetComponent<TextMeshProUGUI>();

        
        texto.SetText("0");
    }

    public void AdicionaMaca()
    {
        Macas++;

        Debug.Log("Maçãs coletadas: " + Macas);

        texto.SetText(Macas.ToString());
    }
}