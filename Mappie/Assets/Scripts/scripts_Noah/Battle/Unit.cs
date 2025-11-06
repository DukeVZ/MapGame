using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Unit : MonoBehaviour
{

    

    public bool isPlayer;

    Unit units;

    private Coroutine AttackTimer;

    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.GetComponent<Unit>())
        {

            Unit units = collision.gameObject.GetComponent<Unit>();


            
                Debug.Log("do something");
                if (isPlayer == true && units.isPlayer == false)
                {
                    Destroy(units.gameObject);
                }
                else if (isPlayer == false && units.isPlayer == true)
                {
                    Destroy(units.gameObject);
                }
            
        }
    }



}
