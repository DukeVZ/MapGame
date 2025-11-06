using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class Test_Unit : MonoBehaviour
{

    private List<GameObject> inRangeEnemies = new List<GameObject>();
    private List<GameObject> inRangeTroops = new List<GameObject>();

    private Battle_System battleSystem;
    
    public float AggroRange;


    void Start()
    {
        battleSystem = GameObject.FindGameObjectWithTag("Manager").GetComponent<Battle_System>();
    }

    // Update is called once per frame
    void Update()
    {
    }
    private void OnTriggerStay(Collider collision)
    {

        // Debug.Log("Hit");
        // Debug.Log(collision.gameObject.tag); forgot rigidBody.
        if (collision.gameObject.tag == "AI_Unit")
        {
            Debug.Log("OIOIOIO");
            GameObject[] Enemys;
            Enemys = GameObject.FindGameObjectsWithTag("AI_Unit");

            GameObject[] Troops;
            Troops = GameObject.FindGameObjectsWithTag("Player");

            foreach (GameObject Enemy in Enemys)
            {
                
                float separation = Vector3.Distance(this.transform.position, Enemy.transform.position);
                

                // Add enemies that are within range
                if (separation <= AggroRange)
                {
                    if (!inRangeEnemies.Contains(Enemy))
                    {
                        
                        inRangeEnemies.Add(Enemy);  // Add to list if not already present
                       
                    }
                }
                else
                {
                    if (inRangeEnemies.Contains(Enemy))
                    {
                        inRangeEnemies.Remove(Enemy);  // Remove if it's out of range
                        
                    }
                }
                
            }

            // Check troops in range
            foreach (GameObject Troop in Troops)
            {
                float separation = Vector3.Distance(this.transform.position, Troop.transform.position);
               

                // Add troops that are within range
                if (separation <= AggroRange)
                {
                    if (!inRangeTroops.Contains(Troop))
                    {
                        inRangeTroops.Add(Troop);  // Add to list if not already present
                        
                    }
                }
                else
                {
                    if (inRangeTroops.Contains(Troop))
                    {
                        inRangeTroops.Remove(Troop);  // Remove if it's out of range
                       
                    }
                }
                
            }
            Debug.Log("Enemy's in range = " + inRangeEnemies.Count);
            Debug.Log("Troops in range = " + inRangeTroops.Count);
            battleSystem.Fight(Troops, Enemys);
            //  Debug.Log("tag"); // used to not get triggers
           
            
            
        }
    }

}
