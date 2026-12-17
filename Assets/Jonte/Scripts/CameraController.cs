using System;
using UnityEditor.Rendering;
using UnityEngine;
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
    private int activeCamera = -1;
    public bool isCameraOpen = false; 



    void Start()
    {
        CloseCameras();

        SwitchCameras(startingCameraIndex); 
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
        }

        activeCamera = cameraIndex;
        Cameras[activeCamera].camera.enabled = true;

        isCameraOpen = true; 

    }
    public void CloseCameras()
    {
        foreach (CameraRoom cam in Cameras)
        {
            if (cam.camera != null)
            {
                cam.camera.enabled = false; 
            }
        }

        activeCamera = -1;
        isCameraOpen = false; 
    }
  
}
