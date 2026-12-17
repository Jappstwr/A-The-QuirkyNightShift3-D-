using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    public GameObject[] fuses;
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("RedFuse"))
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                for (int i = 0; i < fuses.Length; i++)
                {
                    fuses[i].SetActive(false);
                }
                fuses[0].SetActive(true);
            }
        }
        else if (other.CompareTag("GreenFuse"))
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                for (int i = 0; i < fuses.Length; i++)
                {
                    fuses[i].SetActive(false);
                }
                fuses[1].SetActive(true);
            }
        }
        else if (other.CompareTag("BlueFuse"))
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                for (int i = 0; i < fuses.Length; i++)
                {
                    fuses[i].SetActive(false);
                }
                fuses[2].SetActive(true);
            }
        }
        else if (other.CompareTag("YellowFuse"))
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                for (int i = 0; i < fuses.Length; i++)
                {
                    fuses[i].SetActive(false);
                }
                fuses[3].SetActive(true);
            }
        }
        else if (other.CompareTag("PinkFuse"))
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                for (int i = 0; i < fuses.Length; i++)
                {
                    fuses[i].SetActive(false);
                }
                fuses[4].SetActive(true);
            }
        }
        else if (other.CompareTag("FuseBoxLid"))
        {

        }
    }

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            for (int i = 0; i < fuses.Length; i++)
            {
                fuses[i].SetActive(false);
            }
        }
    }
}
