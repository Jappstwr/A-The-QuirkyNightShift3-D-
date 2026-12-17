using UnityEngine;
using UnityEngine.InputSystem;
public class MouseRotation : MonoBehaviour
{
    PlayerInput playerInput;

    InputAction rotationAction;

    //[SerializeField] private float smoothSpeed;

    public Transform cameraTransform;
    public float sensitivity = 0.2f;

    float rotationX;

    [SerializeField] private CameraController camScript; 


    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        rotationAction = playerInput.actions.FindAction("Look");
        
    }

    // Update is called once per frame
    void Update()
    {
        if (camScript.isCameraOpen)
        {
            Cursor.lockState = CursorLockMode.Confined; // maybe i dont know... 
            return;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
        }

            Vector2 mouseDelta = rotationAction.ReadValue<Vector2>();

        transform.Rotate(Vector3.up * mouseDelta.x * sensitivity);

        rotationX -= mouseDelta.y * sensitivity;
        rotationX = Mathf.Clamp(rotationX, -55f, 55f);

        cameraTransform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);

    }
}
