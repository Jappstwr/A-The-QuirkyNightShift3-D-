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
    }

    [Header("Camera Setup")]
    [SerializeField] private CameraRoom[] Cameras;
    [SerializeField] private int startingCameraIndex = 0;

    [Header("Camera State")]
    private int activeCamera = 0;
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
    [SerializeField] GameObject MainCamera;
    [SerializeField] GameObject VhsEffect;

    [SerializeField] private VhsGlitchEffect vhsGlitch;

    //[Header("RolfTrap Script")]
    //[SerializeField] private RolfTrapBehavior rolfTrap; 

    void Start()
    {
        foreach (CameraRoom cam in Cameras)
        {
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

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SwitchCameras(int cameraIndex)
    {
        if (cameraIndex < 0 || cameraIndex >= Cameras.Length)
        {
             return;
        }
           

        CameraRoom newCamera = Cameras[cameraIndex];

        if (newCamera.camera == null)
        {
            return;
        }

        if (activeCamera >= 0)
        {
            Cameras[activeCamera].camera.enabled = false;
            Cameras[activeCamera].camera.gameObject.SetActive(false);
        }

        activeCamera = cameraIndex;

        newCamera.camera.gameObject.SetActive(true);
        newCamera.camera.enabled = true;

        isCameraOpen = true;

        if (isCameraOpen && vhsGlitch != null)
        {
            vhsGlitch.TriggerGlitch();
        }

        UpdateOverloadButton();

        Debug.Log("Camera opened: " + newCamera.cameraRoom);

    }
    public void OverloadActiveCamera()
    {
        if (activeCamera < 0)
            return;

        CameraRoom cam = Cameras[activeCamera];

        if (!cam.canOverload || cam.isBroken || cam.isOverloading)
            return;

        if (fusebox == null || !fusebox.CanUseFuse(cam.fuseColor))
            return;

        StartCoroutine(OverloadRoutine(activeCamera));
    }

    private IEnumerator OverloadRoutine(int cameraIndex)
    {
        CameraRoom cam = Cameras[cameraIndex];

        cam.isOverloading = true;

        overLoading = true; 

        UpdateOverloadButton();

        Debug.Log("OVERLOADING: " + cam.cameraRoom);

        foreach (Light roomLight in cam.roomLights)
        {
            if (roomLight != null)
            {
                roomLight.enabled = true;
                roomLight.intensity = overloadIntensity;
            }
        }

        yield return new WaitForSeconds(overloadDuration);

        foreach (Light roomLight in cam.roomLights)
        {
            if (roomLight != null)
            {
                roomLight.enabled = false;
            }
        }

        cam.isBroken = true;
        cam.isOverloading = false;
        overLoading = false;
        repairCams = false; 

        Debug.Log(cam.fuseColor);

        fusebox.DisableFuse(cam.fuseColor);

        UpdateOverloadButton();

        Debug.Log("Room lights disabled. Fuse used: " + cam.fuseColor);
    }

    public void RepairCamera(int cameraIndex)
    {
        if (cameraIndex < 0 || cameraIndex >= Cameras.Length)
            return;

        CameraRoom cam = Cameras[cameraIndex];

        if (!cam.isBroken)
            return;

        for (int i = 0; i < cam.roomLights.Length; i++)
        {
            if (cam.roomLights[i] != null)
            {
                cam.roomLights[i].enabled = true;
                cam.roomLights[i].intensity = cam.originalIntensities[i];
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

        if (activeCamera >= 0)
        {
            CameraRoom cam = Cameras[activeCamera];

            canShow = cam.canOverload &&
                      !cam.isBroken &&
                      !cam.isOverloading &&
                      fusebox != null &&
                      fusebox.CanUseFuse(cam.fuseColor);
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
            if (Cameras[i].fuseColor == fuseColor &&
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

    public Transform GetRoomCamera(int roomIndex)
    {
        if (roomIndex < 0 || roomIndex >= Cameras.Length)
        {
            Debug.LogWarning("Invalid camera index: " + roomIndex);
            return null;
        }

        if (Cameras[roomIndex].camera == null)
        {
            Debug.LogWarning("No camera assigned at index: " + roomIndex);
            return null;
        }

        return Cameras[roomIndex].camera.transform;
    }
    public void OpenCameras()
    {
        VhsEffect.SetActive(true); 
        MainCamera.SetActive(false);
        CamerassssHolder.SetActive(true);

        SwitchCameras(startingCameraIndex);

        Interact.SetActive(false);
        E.SetActive(false);
        CrossHair.SetActive(false);
    }
    public bool IsRoomOverloading(string roomName)
    {
        foreach (CameraRoom cam in Cameras)
        {
            if (cam.cameraRoom == roomName)
            {
                return cam.isOverloading;
            }
        }

        return false;
    }

    public Transform GetRoomCamera(string roomName)
    {
        foreach (CameraRoom cam in Cameras)
        {
            if (cam.cameraRoom == roomName)
            {
                if (cam.camera != null)
                {
                    return cam.camera.transform;
                }
            }
        }

        return null;
    }
    public void CloseCameras()
    {
        foreach (CameraRoom cam in Cameras)
        {
            if (cam.camera != null)
            {
                cam.camera.enabled = false;
                cam.camera.gameObject.SetActive(false);
            }
        }

        activeCamera = -1;
        isCameraOpen = false;


        if (overloadButton != null)
        {
            overloadButton.SetActive(false);
        }

        VhsEffect.SetActive(false);
        CamerassssHolder.SetActive(false);
        Interact.SetActive(true);
        CrossHair.SetActive(true);
        MainCamera.SetActive(true); 
    }

    //fusebox.DisableFuse("green");
}
