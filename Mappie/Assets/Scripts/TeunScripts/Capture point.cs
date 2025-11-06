using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Capturepoint : MonoBehaviour
{
    public int counter;
    public int statusCP = 0;

    public bool InsideP = false;
    public bool InsideAI = false;
    public int PInside = 0;
    public int AInside = 0;

    public bool Triggered = false;
    public bool AITriggered = false;


    private cpManager cp;
    private void Start()
    {
        cp = FindObjectOfType<cpManager>();
    }
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            PInside++;
            Debug.Log("Player Entered");
            Capturing();
        }
        else if (collider.gameObject.CompareTag("AI_Unit"))
        {
            AInside++;
            Debug.Log("Enemy Entered");
            Capturing();
        }

    }

    private void Capturing ()
    {
       if (PInside > AInside && InsideP == false)
        {
            counter = 0;
            StartCoroutine(CapturePlayer());
            StopCoroutine(CaptureAI());
        }
       else if (PInside < AInside && InsideAI == false)
        {
            counter = 0;
            StartCoroutine (CaptureAI());
            StopCoroutine(CapturePlayer());
        }
       else if (PInside == AInside)
        {
            InsideAI = false;
            InsideP = false;
        }
    }
    IEnumerator CapturePlayer()
    {
        InsideP = true;
        InsideAI = false;
        while (InsideP == true)
        {
            yield return new WaitForSeconds(1f);
            counter++;
            Debug.Log(counter);
            if (counter >= 15)
            {
                Debug.Log("captured");
                statusCP = 1;
                CaptureStatus();
                break;
            }
        }
    }
    IEnumerator CaptureAI()
    {
        InsideAI = true;
        InsideP = false;
        while (InsideAI == true)
        {
            yield return new WaitForSeconds(1f);
            counter++;
            Debug.Log(counter);
            if (counter >= 15)
            {
                Debug.Log("captured");
                statusCP = 2;
                CaptureStatus();
                break;
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PInside--;
        }
        else if (other.gameObject.CompareTag("AI_Unit"))
        {
            AInside--;
        }
        if(PInside <= 0 && AInside <= 0)
        {
            counter = 0;
        }
    }
    private void CaptureStatus()
    {
        if (statusCP == 1 && !Triggered)
        {
            Triggered = true;
            cp.Playerscore();
        }
        else if (statusCP == 2 &&Triggered)
        {
            
            Triggered = false;
            cp.AIscore();
        }
        else if (statusCP == 0)
        {
            Debug.Log("How did this get triggered?");
        }
        else
        {
            Debug.Log("Im more confused about this one");
        }
    }
}
