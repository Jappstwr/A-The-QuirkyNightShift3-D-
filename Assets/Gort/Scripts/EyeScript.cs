using NUnit.Framework;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EyeScript : MonoBehaviour
{
    public List<GameObject> Eyes;

    public float RestTimer;
    public float maxRestValue;
    public float minRestValue;

    public float ActiveTimer;
    public float maxActiveValue;
    public float minActiveValue;

    public float FlickerTimer;
    public float maxFlickerValue;
    public float minFlickerValue;

    public float OffTimer;
    public float maxOffValue;
    public float minOffValue;

    public bool isOn;
    public bool isResting;

    void Start()
    {
        isOn = true;
        RestTimer = maxRestValue;
        FlickerTimer = maxFlickerValue;
        OffTimer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (isResting)
        {
            isOn = true;
            RestTimer -= Time.deltaTime;
            if (RestTimer <= 0)
            {
                RestTimer = Random.Range(minRestValue, maxRestValue);
                isResting = false;
                ActiveTimer = Random.Range(minActiveValue, maxActiveValue);
            }
        }
        else
        {
            ActiveTimer -= Time.deltaTime;
            if (ActiveTimer <= 0)
            {
                isResting = true;
            }
            else
            {
                if (isOn)
                {
                    FlickerTimer -= Time.deltaTime;
                    if (FlickerTimer <= 0)
                    {
                        FlickerTimer = Random.Range(minFlickerValue, maxFlickerValue);
                        isOn = false;
                        OffTimer = Random.Range(minOffValue, maxOffValue);
                    }
                }
                else
                {
                    OffTimer -= Time.deltaTime;
                    if (OffTimer <= 0)
                    {
                        isOn = true;
                    }
                }
            }
        }
        if (isOn)
        {
            for (int i = 0; i < Eyes.Count; i++)
            {
                Eyes[i].SetActive(true);
            }
        }
        else
        {
            for (int i = 0; i < Eyes.Count; i++)
            {
                Eyes[i].SetActive(false);
            }
        }
    }
}
