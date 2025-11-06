using System.Collections;
using UnityEngine;


public class MoneyTower : MonoBehaviour
{
    public float moneyInterval = 1f;      // Time between money gains (seconds)
    public int moneyPerInterval = 2;      // Amount of money per interval

    private Money_Gain moneyScript;

    void Start()
    {
        moneyScript = FindObjectOfType<Money_Gain>(); // Finds the money system in the scene
        StartCoroutine(MoneyGenerator());
    }

    IEnumerator MoneyGenerator()
    {
        while (true)
        {
            yield return new WaitForSeconds(moneyInterval);
            if (moneyScript != null)
            {
                moneyScript.money += moneyPerInterval;
                moneyScript.Display.text = moneyScript.money.ToString();
            }
        }
    }
}
