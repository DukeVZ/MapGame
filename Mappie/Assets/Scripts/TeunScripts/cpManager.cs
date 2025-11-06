using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
//made by noah
public class cpManager : MonoBehaviour
{
    public int toWin;
    public int points;
    private int Pcon;
    private int AIcon;
    // Start is called before the first frame update
    void Start()
    {
        AIcon = 0 - toWin;
        Pcon = 0 + toWin;
    }

    public void Playerscore()
    {
        points++;
        if (Pcon == points) 
        {
            SceneManager.LoadScene("WinScreen");
        }
    }
    public void AIscore()
    {
        points--;
        if (AIcon == points)
        {
            SceneManager.LoadScene("LoseScreen");
        }
    }
}
