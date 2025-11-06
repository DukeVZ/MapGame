using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerControl : MonoBehaviour
{
    Transform Enemy;
    float dist;
    public float howClose;
    public Transform head, barrel;
    public GameObject projectiles;
    public float fireRate, nextFire;

    void Start()
    {
        FindEnemy();
    }

    void Update()
    {
        if (Enemy == null)
        {
            FindEnemy();
            if (Enemy == null)
            {
                return; // No enemy found so skip update
            }
        }

        dist = Vector3.Distance(Enemy.position, transform.position);

        if (dist <= howClose)
        {
            head.LookAt(Enemy);

            if (Time.time >= nextFire)
            {
                nextFire = Time.time + 1f / fireRate;
                Shoot();
            }
        }
    }
    void FindEnemy()
    {
        GameObject enemyGO = GameObject.FindGameObjectWithTag("AI_Unit");
        if (enemyGO != null)
            Enemy = enemyGO.transform;
        else
            Enemy = null;
    }

    void Shoot()
    {
        GameObject clone = Instantiate(projectiles, barrel.position, head.rotation);
        clone.GetComponent<Rigidbody>().AddForce(head.forward * 5000);
        Destroy(clone, 10);
    }
}



