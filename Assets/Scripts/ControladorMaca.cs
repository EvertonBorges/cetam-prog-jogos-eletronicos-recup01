using TMPro;
using UnityEngine;

public class ControladorMaca : MonoBehaviour
{
public TextMeshProUGUI texto;

   private int maca = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        texto.SetText("0");
    }

    // Update is called once per frame
    public void MacasColetada ()
    {
        maca++;
        texto.SetText(maca.ToString());
    }
}
