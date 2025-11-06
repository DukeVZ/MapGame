using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class UnitSelectionManager : MonoBehaviour
{
    public static UnitSelectionManager Instance { get; set; }

    public List < GameObject> allUnitsList = new List<GameObject>();
    public List < GameObject> unitsSelected = new List<GameObject>();

    public LayerMask clickable;
    public LayerMask ground;
    public GameObject groundMarker;

    private Camera cam;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        { 
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        cam = Camera.main;
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            // checks if hitting is clickable object
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, clickable))
            {
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    MultiSelect(hit.collider.gameObject);
                }
                else
                {
                    selectByClicking(hit.collider.gameObject);
                }

            }
            else // if not hitting a clickable object
            {
                if (Input.GetKey(KeyCode.RightShift) == false)
                {
                    DeselectAll();
                }

            }
        }

        if (Input.GetMouseButtonDown(1) && unitsSelected.Count > 0)
        {
            RaycastHit hit;
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            // checks if hitting is clickable object
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, ground))
            {
                groundMarker.transform.position = hit.point;
                groundMarker.SetActive(false);
                groundMarker.SetActive(true);
            }


        }
    }

    public void DeselectAll()
    {  
        foreach (var unit in unitsSelected)
        {
            if (unit != null)
            {
                enableUnitMovement(unit, false);
                TriggerSelectionIndicator(unit, false);
            }
            
        }
        groundMarker.SetActive(false);
        unitsSelected.Clear();
    }

    private void MultiSelect(GameObject unit)
    {
        if (unitsSelected.Contains(unit) == false)
        {
            unitsSelected.Add(unit);
            TriggerSelectionIndicator (unit, true);
            enableUnitMovement(unit, true);
        }
        else 
        {
            enableUnitMovement(unit, true);
            TriggerSelectionIndicator(unit, false);
            unitsSelected.Remove(unit);
        }        
    }

    private void selectByClicking(GameObject unit)
    {
        DeselectAll();
        unitsSelected.Add(unit);
        TriggerSelectionIndicator(unit, true);
        enableUnitMovement(unit, true);
    }

    private void enableUnitMovement(GameObject unit, bool shouldMove)
    {
        unit.GetComponent<Unit_Movement>().enabled = shouldMove;
    }
    private void TriggerSelectionIndicator(GameObject unit, bool isVisible)
    { 
        unit.transform.GetChild(0).gameObject.SetActive(isVisible);
    }

    internal void DragSelect(GameObject unit)
    {
        if (unitsSelected.Contains(unit) == false)
        {
            unitsSelected.Add(unit);
            TriggerSelectionIndicator(unit, true);
            enableUnitMovement(unit, true);
        }
            
    }
}
    