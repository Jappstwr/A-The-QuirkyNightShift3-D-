using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    public GameObject[] fuses;
    public Animator fuseBoxAnimator;
    public Animator ventButtonAnimator;
    private Collider currentObject;
    public TextMeshProUGUI E;
    public FuseBox fb;
    public GameObject ventLight;
    public CameraController cameraController;

    public AudioSource fleshlight;
    public AudioClip placeFuse;
    public AudioClip missPlaceFuse;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RedFuse") ||
            other.CompareTag("GreenFuse") ||
            other.CompareTag("BlueFuse") ||
            other.CompareTag("YellowFuse") ||
            other.CompareTag("PinkFuse") ||
            other.CompareTag("FuseBoxLid") ||
            other.CompareTag("VentButton") ||
            other.CompareTag("Monitor"))
        {
            currentObject = other;
            E.gameObject.SetActive(true);
        }
        else if (other.CompareTag("RedFuseinBox") ||
            other.CompareTag("GreenFuseinBox") ||
            other.CompareTag("BlueFuseinBox") ||
            other.CompareTag("YellowFuseinBox") ||
            other.CompareTag("PinkFuseinBox"))
        {
            if (fuseBoxAnimator.GetBool("Open"))
            {
                currentObject = other;
                for (int i = 0; i < fuses.Length; i++)
                {
                    if (fuses[i].activeSelf && !currentObject.GetComponent<MeshRenderer>().enabled)
                    {
                        E.gameObject.SetActive(true);
                        break;
                    }
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (currentObject == other)
        {
            currentObject = null;
            E.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        // VENT BUTTON - HOLD
        bool holdingE = Keyboard.current != null &&
                Keyboard.current.eKey.isPressed;

        bool holdingMouse = Mouse.current != null &&
                            Mouse.current.leftButton.isPressed;

        if (currentObject != null && currentObject.CompareTag("VentButton"))
        {
            bool pressed = holdingE || holdingMouse;

            ventButtonAnimator.SetBool("Pressed", pressed);
            ventLight.SetActive(pressed);
            fleshlight.volume = pressed ? 1f : 0f;
        }
        else
        {
            ventButtonAnimator.SetBool("Pressed", false);
            ventLight.SetActive(false);
            fleshlight.volume = 0f;
        }

        //drop
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            for (int i = 0; i < fuses.Length; i++)
            {
                fuses[i].gameObject.SetActive(false);
            }
        }


        //interact
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
                return;
        }

        if (currentObject == null)
            return;

        if (currentObject.CompareTag("RedFuse"))
            SelectFuse(0);

        else if (currentObject.CompareTag("GreenFuse"))
            SelectFuse(1);

        else if (currentObject.CompareTag("BlueFuse"))
            SelectFuse(2);

        else if (currentObject.CompareTag("YellowFuse"))
            SelectFuse(3);

        else if (currentObject.CompareTag("PinkFuse"))
            SelectFuse(4);

        else if (currentObject.CompareTag("FuseBoxLid"))
            ToggleFuseBox();

        else if (currentObject.CompareTag("RedFuseinBox"))
            PlaceFuse(0);

        else if (currentObject.CompareTag("GreenFuseinBox"))
            PlaceFuse(1);

        else if (currentObject.CompareTag("BlueFuseinBox"))
            PlaceFuse(2);

        else if (currentObject.CompareTag("YellowFuseinBox"))
            PlaceFuse(3);

        else if (currentObject.CompareTag("PinkFuseinBox"))
            PlaceFuse(4);

        else if (currentObject.CompareTag("Monitor"))
        {
            cameraController.isCameraOpen = true;
            cameraController.OpenCameras(); 
        }
           

        else if (currentObject.CompareTag("VentButton"))
        {
            ventButtonAnimator.SetBool("Pressed", true);
        }
    }

    private void SelectFuse(int index)
    {
        for (int i = 0; i < fuses.Length; i++)
        {
            fuses[i].SetActive(false);
        }

        fuses[index].SetActive(true);
    }

    private void ToggleFuseBox()
    {
        bool isOpen = fuseBoxAnimator.GetBool("Open");
        fuseBoxAnimator.SetBool("Open", !isOpen);
    }

    private void PlaceFuse(int Index)
    {
        for (int i = 0; i < fuses.Length; i++)
        {
            if (fuses[i].activeSelf && !currentObject.GetComponent<MeshRenderer>().enabled)
            {
                if (i == Index)
                {
                    currentObject.GetComponent<MeshRenderer>().enabled = true;
                    FuseBoxCanUse(i);
                    cameraController.RepairCameraForFuse(GetFuseColor(i));
                    fuses[i].SetActive(false);
                    SoundFXScript.Instance.PlaySoundEffect(placeFuse, 1f);
                    return;
                }
                else
                {
                    //boom
                    SoundFXScript.Instance.PlaySoundEffect(missPlaceFuse, 1f);
                    fuses[i].SetActive(false);
                }
            }
        }
    }

    private void FuseBoxCanUse(int i)
    {
        if (i == 0)
            fb.canUseRed = true;
        else if (i == 1)
            fb.canUseGreen = true;
        else if (i == 2)
            fb.canUseBlue = true;
        else if (i == 3)
            fb.canUseYellow = true;
        else if (i == 4)
            fb.canUsePink = true;
    }

    private string GetFuseColor(int i)
    {
        if (i == 0) return "red";
        if (i == 1) return "green";
        if (i == 2) return "blue";
        if (i == 3) return "yellow";
        if (i == 4) return "pink";

        return "";
    }
}
