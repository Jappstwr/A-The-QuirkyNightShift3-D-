using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class FuseBox : MonoBehaviour
{
    public GameObject[] fuses;
    public bool canUseRed = true;
    public bool canUseGreen = true;
    public bool canUseBlue = true;
    public bool canUseYellow = true;
    public bool canUsePink = true;
    public bool CanUseFuse(string color)
    {
        if (color == "red")
        {
            return canUseRed;
        }

        if (color == "green")
        {
            return canUseGreen;
        }

        if (color == "blue")
        {
            return canUseBlue;
        }

        if (color == "yellow")
        {
            return canUseYellow;
        }

        if (color == "pink")
        {
            return canUsePink;
        }

        return false;
    }
    public void DisableFuse(string color)
    {
        if (color == "red")
        {
            fuses[0].GetComponent<MeshRenderer>().enabled = false;
            canUseRed = false;
        }
        else if (color == "green")
        {
            fuses[1].GetComponent<MeshRenderer>().enabled = false;
            canUseGreen = false;
        }
        else if (color == "blue")
        {
            fuses[2].GetComponent<MeshRenderer>().enabled = false;
            canUseBlue = false;
        }
        else if (color == "yellow")
        {
            fuses[3].GetComponent<MeshRenderer>().enabled = false;
            canUseYellow = false;
        }
        else if (color == "pink")
        {
            fuses[4].GetComponent<MeshRenderer>().enabled = false;
            canUseBlue = false;
        }
    }

    public void EnableFuse(string color)
    {
        if (color == "red")
        {
            canUseRed = true;
            fuses[0].GetComponent<MeshRenderer>().enabled = true;
        }
        else if (color == "green")
        {
            canUseGreen = true;
            fuses[1].GetComponent<MeshRenderer>().enabled = true;
        }
        else if (color == "blue")
        {
            canUseBlue = true;
            fuses[2].GetComponent<MeshRenderer>().enabled = true;
        }
        else if (color == "yellow")
        {
            canUseYellow = true;
            fuses[3].GetComponent<MeshRenderer>().enabled = true;
        }
        else if (color == "pink")
        {
            canUsePink = true;
            fuses[4].GetComponent<MeshRenderer>().enabled = true;
        }

        Debug.Log(color + " fuse enabled!");
    }
}
