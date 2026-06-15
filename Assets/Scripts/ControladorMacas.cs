using TMPro;
using UnityEngine;

public class ControladorMacas : MonoBehaviour
{
    private TextMeshProUGUI texto;
    private int macas = 0;

    void Start()
    {
        
        texto = GetComponent<TextMeshProUGUI>();

        
        texto.SetText("0");
    }

    public void AdicionaMaca()
    {
        macas++;

        Debug.Log("Maçãs coletadas: " + macas);

        texto.SetText(macas.ToString());
    }
}
