using TMPro;
using UnityEngine;

public class Controladormaca : MonoBehaviour
{
  public TextMeshProUGUI text;
  public AudioSource AudioSource;
    int Maca = 0;
    void Start()
    {
       text.SetText("0");
    }

    public void MacaColetada()
    {
        Maca++;
        AudioSource.Play();
        text.SetText(Maca.ToString());
        
    }
}
