using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class EnemyMove : MonoBehaviour
{
    public float moveInterval = 3f;  // Time between random moves
    public float maxMoveDistance = 10f;  // Max distance for the random move
    public float aggroRange = 15f;  // Detection range
    public Transform ClosestPlayer;  // Reference to the player's transform

    public LayerMask Clickable;  // Layer the player is on

    private NavMeshAgent agent;

    private void Start()
    {
        agent = agent == null ? GetComponent<NavMeshAgent>() : agent;
        InvokeRepeating("HandleMovement", 0f, moveInterval);
    }

    private void Update()
    {
        float closestDistance = 999999999999999999f;
        foreach (GameObject playerUnit in PlayerManager.Instance.PlayerUnits)
        {
            float distance = Vector3.Distance(transform.position, playerUnit.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                ClosestPlayer = playerUnit.transform;
            }

        }
    }
    void HandleMovement()
    {
        if (PlayerInAggroRange())
        {
            // Chase the player
            agent.SetDestination(ClosestPlayer.position);
        }
        else
        {
            MoveRandomly();
        }
    }

    bool PlayerInAggroRange()
    {
        RaycastHit hit;
        Vector3 directionToPlayer = (ClosestPlayer.position - transform.position).normalized;
        
        // Raycast towards the player to check if there’s a clear line of sight
        if (Physics.Raycast(transform.position, directionToPlayer, out hit, aggroRange, Clickable))
        {
            Debug.Log("test");
            /* if (hit.transform == player)
             {
                 return true;
             }*/
            return true;
        }

        return false;
    }

    void MoveRandomly()
    {
        Vector3 randomDirection = Random.insideUnitSphere * maxMoveDistance;
        randomDirection += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, maxMoveDistance, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}

