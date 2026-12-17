using System;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using static CameraController;

public class CameraController : MonoBehaviour
{
    [System.Serializable]
    public class CameraRoom
    {
        public Camera camera;
        public string cameraRoom; 
    }

    [Header("Camera Setup")]
    [SerializeField] private CameraRoom[] Cameras;
    [SerializeField] private int startingCameraIndex = 0;

    [Header("Camera State")]
    private int activeCamera = 0;
    public bool isCameraOpen = false;

    [SerializeField] private FuseBox fusebox; 

    void Start()
    {
        CloseCameras();

        //SwitchCameras(startingCameraIndex); 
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

        if (activeCamera >= 0)
        {
            Cameras[activeCamera].camera.enabled = false;
            Cameras[activeCamera].camera.gameObject.SetActive(false);
        }

        activeCamera = cameraIndex;
        activeCamera = cameraIndex;

        Cameras[activeCamera].camera.gameObject.SetActive(true);
        Cameras[activeCamera].camera.enabled = true;

        isCameraOpen = true;
        Debug.Log("Camera opened: " + Cameras[activeCamera].cameraRoom);

        
    }
    public void CloseCameras()
    {
        foreach (CameraRoom cam in Cameras)
        {
            if (cam.camera != null)
            {
                cam.camera.enabled = false; 
                Cameras[activeCamera].camera.gameObject.SetActive(false);
            }
        }

        activeCamera = 0;
        isCameraOpen = false;
    }


    //fusebox.DisableFuse("green");
}
