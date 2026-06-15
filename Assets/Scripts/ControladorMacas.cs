using TMPro;
using UnityEngine;

public class ControladorMacas : MonoBehaviour
{

    public TextMeshProUGUI texto;
    public AudioSource audioSource;
    private int macas = 0;

    public void AdicionaMaca()
    {
        macas++;
        audioSource.Play();
        texto.SetText(macas.ToString());
    }

}
