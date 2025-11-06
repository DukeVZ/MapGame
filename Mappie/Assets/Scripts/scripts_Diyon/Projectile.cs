using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("AI_Unit"))
        {
            Destroy(collision.gameObject); 
            Destroy(gameObject);             
        }
    }
}
