using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Money_Gain : MonoBehaviour
{
    // Start is called before the first frame update
    public int money;
    public TMP_Text Display;
    public int earn = 1;
    void Start()
    {
        StartCoroutine(Gain());
    }
    IEnumerator Gain()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            money += earn;
            //Debug.Log(money);
            Display.text = money.ToString();
        }
    }
    // Update is called once per frame
    void Update()
    {
        /*money++;
        Debug.Log(money);
        Display.text = money.ToString();*/
        
    }
}
