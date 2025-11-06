using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.UI;


public class BuildingManager : MonoBehaviour
{
    [SerializeField] private Transform House1;
    [SerializeField] private Transform House2;
    [SerializeField] private Transform House3;
    [SerializeField] private LayerMask placementLayerMask;

    [SerializeField] private Button house1Button;
    [SerializeField] private Button house2Button;
    [SerializeField] private Button house3Button;

    private Transform selectedHouse = null; // Stores house

    private Money_Gain moneySystem;

    private void Start()
    {
        house1Button.onClick.AddListener(() => SelectHouse(House1));
        house2Button.onClick.AddListener(() => SelectHouse(House2));
        house3Button.onClick.AddListener(() => SelectHouse(House3));

        moneySystem = FindObjectOfType<Money_Gain>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && selectedHouse != null)
        {
            TryPlaceBuilding(selectedHouse);
        }
    }

    private void SelectHouse(Transform housePrefab)
    {
        selectedHouse = housePrefab;
    }

    private void TryPlaceBuilding(Transform housePrefab)
    {
        // Check cost of buiulding
        BuildingCost costScript = housePrefab.GetComponent<BuildingCost>();
        int buildingCost = costScript != null ? costScript.cost : 0;

        if (moneySystem.money >= buildingCost)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, placementLayerMask))
            {
                Vector3 spawnPosition = hit.point;
                spawnPosition.y = 2f;

                Quaternion spawnRotation = Quaternion.Euler(0, 180, 0);

                Instantiate(housePrefab, spawnPosition, spawnRotation);

                moneySystem.money -= buildingCost;
                moneySystem.Display.text = moneySystem.money.ToString();

                selectedHouse = null;
            }
        }
        else
        {
            Debug.Log("Not enough money to place building!");
        }
    }
}
