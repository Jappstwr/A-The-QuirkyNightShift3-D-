using System;
using UnityEngine;
using System.Collections;

public class CameraController : MonoBehaviour
{
    [System.Serializable]
    public class CameraRoom
    {
        public Camera camera;
        public string cameraRoom;

        [Header("Overload Settings")]
        public bool canOverload = true;
        public string fuseColor;
        public Light[] roomLights;

        [HideInInspector] public bool isBroken = false;
        [HideInInspector] public bool isOverloading = false;
        [HideInInspector] public float[] originalIntensities;

        [Header("Kloker Settings")]
        [HideInInspector] public bool isKlokerDisabled = false;
    }

    public event System.Action<int> OnCameraChanged;

    [Header("Camera Setup")]
    [SerializeField] private CameraRoom[] Cameras;
    [SerializeField] private int startingCameraIndex = 0;

    [Header("Camera State")]
    private int activeCamera = -1;
    public bool isCameraOpen = false;

    [Header("Overload Settings")]
    [SerializeField] private float overloadIntensity = 100000f;
    [SerializeField] private float overloadDuration = 1.5f;
    [SerializeField] public bool overLoading;
    [SerializeField] public bool repairCams;

    [Header("References")]
    [SerializeField] private FuseBox fusebox;
    [SerializeField] private GameObject overloadButton;

    public GameObject CamerassssHolder;
    public GameObject Interact;
    public GameObject E;
    public GameObject CrossHair;

    [SerializeField] private GameObject MainCamera;
    [SerializeField] private GameObject VhsEffect;

    [Header("Kloker Effects")]
    [SerializeField] private GameObject klokerStaticEffect;
    [SerializeField] private VhsGlitchEffect vhsGlitch;


    void Start()
    {
        // Save the original light intensities.
        foreach (CameraRoom cam in Cameras)
        {
            if (cam == null)
            {
                continue;
            }

            if (cam.roomLights == null)
            {
                cam.originalIntensities = new float[0];
                continue;
            }

            cam.originalIntensities = new float[cam.roomLights.Length];

            for (int i = 0; i < cam.roomLights.Length; i++)
            {
                if (cam.roomLights[i] != null)
                {
                    cam.originalIntensities[i] = cam.roomLights[i].intensity;
                }
            }
        }

        CloseCameras();
    }
    public void SwitchCameras(int cameraIndex)
    {
        if (Cameras == null ||
            cameraIndex < 0 ||
            cameraIndex >= Cameras.Length)
        {
            return;
        }

        CameraRoom newCamera = Cameras[cameraIndex];

        if (newCamera == null || newCamera.camera == null)
        {
            return;
        }

        if (activeCamera >= 0 && activeCamera < Cameras.Length)
        {
            if (Cameras[activeCamera] != null &&
                Cameras[activeCamera].camera != null)
            {
                Cameras[activeCamera].camera.enabled = false;
                Cameras[activeCamera].camera.gameObject.SetActive(false);
            }
        }

        activeCamera = cameraIndex;

        OnCameraChanged?.Invoke(activeCamera);

        newCamera.camera.gameObject.SetActive(true);
        newCamera.camera.enabled = true;

        isCameraOpen = true;

        // Normal camera-switch glitch.
        if (vhsGlitch != null)
        {
            vhsGlitch.TriggerGlitch();
        }

        UpdateOverloadButton();

        Debug.Log("Camera opened: " + newCamera.cameraRoom);
    }


    public void OpenCameras()
    {
        if (VhsEffect != null)
        {
            VhsEffect.SetActive(true);
        }

        if (MainCamera != null)
        {
            MainCamera.SetActive(false);
        }

        if (CamerassssHolder != null)
        {
            CamerassssHolder.SetActive(true);
        }

        if (Interact != null)
        {
            Interact.SetActive(false);
        }

        if (E != null)
        {
            E.SetActive(false);
        }

        if (CrossHair != null)
        {
            CrossHair.SetActive(false);
        }

        SwitchCameras(startingCameraIndex);
    }


    public void CloseCameras()
    {
        if (Cameras != null)
        {
            foreach (CameraRoom cam in Cameras)
            {
                if (cam != null && cam.camera != null)
                {
                    cam.camera.enabled = false;
                    cam.camera.gameObject.SetActive(false);
                }
            }
        }

        activeCamera = -1;
        isCameraOpen = false;

        if (overloadButton != null)
        {
            overloadButton.SetActive(false);
        }

        if (VhsEffect != null)
        {
            VhsEffect.SetActive(false);
        }

        if (CamerassssHolder != null)
        {
            CamerassssHolder.SetActive(false);
        }

        if (Interact != null)
        {
            Interact.SetActive(true);
        }

        //if (E != null)
        //{
        //    E.SetActive(true);
        //}

        if (CrossHair != null)
        {
            CrossHair.SetActive(true);
        }

        if (MainCamera != null)
        {
            MainCamera.SetActive(true);
        }

        if (klokerStaticEffect != null)
        {
            klokerStaticEffect.SetActive(false);
        }
    }
    public void OverloadActiveCamera()
    {
        if (activeCamera < 0 || activeCamera >= Cameras.Length)
        {
            return;
        }

        CameraRoom cam = Cameras[activeCamera];

        if (cam == null)
        {
            return;
        }

        if (!cam.canOverload || cam.isBroken || cam.isOverloading)
        {
            return;
        }

        if (fusebox == null || !fusebox.CanUseFuse(cam.fuseColor))
        {
            return;
        }

        StartCoroutine(OverloadRoutine(activeCamera));
    }


    private IEnumerator OverloadRoutine(int cameraIndex)
    {
        CameraRoom cam = Cameras[cameraIndex];

        cam.isOverloading = true;
        overLoading = true;

        UpdateOverloadButton();

        Debug.Log("OVERLOADING: " + cam.cameraRoom);

        if (cam.roomLights != null)
        {
            foreach (Light roomLight in cam.roomLights)
            {
                if (roomLight != null)
                {
                    roomLight.enabled = true;
                    roomLight.intensity = overloadIntensity;
                }
            }
        }

        yield return new WaitForSeconds(overloadDuration);

        if (cam.roomLights != null)
        {
            foreach (Light roomLight in cam.roomLights)
            {
                if (roomLight != null)
                {
                    roomLight.enabled = false;
                }
            }
        }

        cam.isBroken = true;
        cam.isOverloading = false;

        overLoading = false;
        repairCams = false;

        fusebox.DisableFuse(cam.fuseColor);

        UpdateOverloadButton();

        Debug.Log("Room lights disabled. Fuse used: " + cam.fuseColor);
    }


    public void RepairCamera(int cameraIndex)
    {
        if (cameraIndex < 0 || cameraIndex >= Cameras.Length)
        {
            return;
        }

        CameraRoom cam = Cameras[cameraIndex];

        if (cam == null || !cam.isBroken)
        {
            return;
        }

        if (cam.roomLights != null)
        {
            for (int i = 0; i < cam.roomLights.Length; i++)
            {
                if (cam.roomLights[i] != null)
                {
                    cam.roomLights[i].enabled = true;

                    if (cam.originalIntensities != null &&
                        i < cam.originalIntensities.Length)
                    {
                        cam.roomLights[i].intensity =
                            cam.originalIntensities[i];
                    }
                }
            }
        }

        cam.isBroken = false;
        repairCams = true;

        UpdateOverloadButton();

        Debug.Log("Camera repaired: " + cam.cameraRoom);
    }


    private void UpdateOverloadButton()
    {
        if (overloadButton == null)
        {
            return;
        }

        bool canShow = false;

        if (activeCamera >= 0 && activeCamera < Cameras.Length)
        {
            CameraRoom cam = Cameras[activeCamera];

            if (cam != null)
            {
                canShow = cam.canOverload &&
                          !cam.isBroken &&
                          !cam.isOverloading &&
                          fusebox != null &&
                          fusebox.CanUseFuse(cam.fuseColor);
            }
        }

        overloadButton.SetActive(canShow);
    }

    public void RepairCameraForFuse(string fuseColor)
    {
        if (fusebox == null)
        {
            Debug.LogError("CameraController has no FuseBox assigned!");
            return;
        }

        fusebox.EnableFuse(fuseColor);

        Debug.Log("Restoring fuse: " + fuseColor);

        for (int i = 0; i < Cameras.Length; i++)
        {
            if (Cameras[i] != null &&
                Cameras[i].fuseColor == fuseColor &&
                Cameras[i].isBroken)
            {
                RepairCamera(i);
                return;
            }
        }

        Debug.LogWarning("No broken camera uses the " + fuseColor + " fuse.");
    }

    public bool IsRoomOverloading(int roomIndex)
    {
        if (roomIndex < 0 || roomIndex >= Cameras.Length)
            return false;

        return Cameras[roomIndex].isOverloading;
    }


    public bool IsRoomOverloading(string roomName)
    {
        foreach (CameraRoom cam in Cameras)
        {
            if (cam != null && cam.cameraRoom == roomName)
            {
                return cam.isOverloading;
            }
        }

        return false;
    }


    public Transform GetRoomCamera(int roomIndex)
    {
        if (roomIndex < 0 || roomIndex >= Cameras.Length)
        {
            Debug.LogWarning("Invalid camera index: " + roomIndex);
            return null;
        }

        if (Cameras[roomIndex] == null ||
            Cameras[roomIndex].camera == null)
        {
            Debug.LogWarning("No camera assigned at index: " + roomIndex);
            return null;
        }

        return Cameras[roomIndex].camera.transform;
    }
    public Transform GetRoomCamera(string roomName)
    {
        foreach (CameraRoom cam in Cameras)
        {
            if (cam != null && cam.cameraRoom == roomName)
            {
                if (cam.camera != null)
                {
                    return cam.camera.transform;
                }
            }
        }

        return null;
    }

    public bool IsKlokerCameraDisabled(int cameraIndex)
    {
        if (cameraIndex < 0 || cameraIndex >= Cameras.Length)
        {
            return false;
        }

        if (Cameras[cameraIndex] == null)
        {
            return false;
        }

        return Cameras[cameraIndex].isKlokerDisabled;
    }


    public void DisableKlokerCamera(int cameraIndex, float duration)
    {
        if (cameraIndex < 0 || cameraIndex >= Cameras.Length)
        {
            return;
        }

        if (Cameras[cameraIndex] == null)
        {
            return;
        }


        if (Cameras[cameraIndex].isKlokerDisabled)
        {
            return;
        }

        StartCoroutine(KlokerDisableRoutine(cameraIndex, duration));
    }


    private IEnumerator KlokerDisableRoutine(int cameraIndex, float duration)
    {
        Cameras[cameraIndex].isKlokerDisabled = true;

        Debug.Log("Kloker disabled: " + Cameras[cameraIndex].cameraRoom);

        yield return new WaitForSeconds(duration);

        Cameras[cameraIndex].isKlokerDisabled = false;

        Debug.Log("Kloker restored: " + Cameras[cameraIndex].cameraRoom);
    }

    public int GetActiveCamera()
    {
        return activeCamera;
    }


    public int GetCameraCount()
    {
        return Cameras != null ? Cameras.Length : 0;
    }
}
    //fusebox.DisableFuse("green");

