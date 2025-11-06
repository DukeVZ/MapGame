using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class Battle_System : MonoBehaviour
{
    private int P_hit;
    private int AI_hit;
    private int numb;
    System.Random rand = new System.Random();

    private float targetTime = 3f; // timer duration
    public bool timerOn = false; // Is the timer running

    private float TimeNeeded = 3f;
    void Update()
    {
        targetTime -= Time.deltaTime;

        if (targetTime <= 0.0f)
        {
            timerEnded();
        }

    }
  
void timerEnded()
{
        timerOn = false;
        targetTime = TimeNeeded;
}
public void Fight(GameObject[] P_objects, GameObject[] AI_objects)
    {
        if (P_objects.Length >= AI_objects.Length)
        {
            foreach (GameObject obj in AI_objects)
            {                
                Destroy(obj);
            }
        }
        else 
        {
            foreach (GameObject obj in P_objects)
            {
                Destroy(obj);
            }
        }
        /*
        if (timerOn == false)
        {
            timerOn = true;
            
            targetTime = TimeNeeded; // sets timer 
            foreach (GameObject obj in P_objects)
            {
                PlayerHit(P_objects);
            }

            foreach (GameObject obj in AI_objects)
            {
                AIHit(AI_objects);
            }
            

            for (int i = 0; i < P_hit; i++)
            {
                Debug.Log("destroyed player number " + numb);
                numb = rand.Next(0, P_hit);
                // hier kan last minute code voordat de char dood gaat.
                Destroy(P_objects[numb]);
                
            }

            for (int i = 0; i < AI_hit; i++)
            {
                Debug.Log("destroyed AI number " + numb);
                numb = rand.Next(0, P_hit);
                // hier kan last minute code voordat de char dood gaat.
                Destroy(AI_objects[numb]);
                
            }
          }  
        */
    }
    public void PlayerHit(GameObject[] P_objects)
    {
        foreach (GameObject obj in P_objects)
        {
            numb = rand.Next(1, 6);
            if (numb == 3)
            {
                P_hit++;
            }
            numb = 0;
        }
    }
    public void AIHit(GameObject[] AI_objects)
    {
        foreach (GameObject obj in AI_objects)
        {
            numb = rand.Next(1, 6);
            if (numb == 3)
            {
                AI_hit++;
            }
            numb = 0;
        }
    }
}
