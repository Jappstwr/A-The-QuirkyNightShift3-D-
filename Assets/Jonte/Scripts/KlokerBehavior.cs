using UnityEngine;
using System.Collections;

public class KlokerBehavior : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CameraController cameraController;
    [SerializeField] private VhsGlitchEffect vhsGlitch;

    [Header("Waypoints")]
    [SerializeField] private Waypoints[] cameraWaypoints;
    [SerializeField] private Waypoints jumpscareWaypoint;

    [Header("AI Settings")]
    [SerializeField] private int aiLevel = 1;
    [SerializeField] private float checkInterval = 20f;

    [Header("Appearance")]
    [SerializeField] private float disappearTime = 3f;

    [Header("Watching")]
    [SerializeField] private float attackTime = 1f;
    [SerializeField] private float visibleDistortion = 0.35f;
    [SerializeField] private float disabledDistortion = 1f;

    [Header("Attack")]
    [SerializeField] private Animator klokerAnimator;
    [SerializeField] private string jumpscareTrigger = "Jumpscare";
    [SerializeField] private AudioSource jumpscareSound;
    [SerializeField] private GameObject jumpscareVisual;
    [SerializeField] private float jumpscareDuration = 2f;
    [SerializeField] private float attackCooldown = 20f;

    [Header("Camera Disruption")]
    [SerializeField] private float minDisableTime = 10f;
    [SerializeField] private float maxDisableTime = 20f;

    private bool isPresent;
    private bool isAttacking;

    private int currentCameraIndex = -1;

    private float checkTimer;
    private float watchTimer;
    private float disappearTimer;

    private bool isCoolingDown;

    private float appliedDistortion = -1f;

    [Header("Kloker Model")]
    [SerializeField] private Transform klokerModel;

    private Renderer[] klokerRenderers;


    void Start()
    {
        if (klokerModel != null)
        {
            klokerRenderers = klokerModel.GetComponentsInChildren<Renderer>(true);

            Debug.Log("Kloker found renderers: " + klokerRenderers.Length);
        }
        else
        {
            Debug.LogError("Kloker Model has not been assigned!");
        }


        HideKloker();

        if (jumpscareVisual != null)
        {
            jumpscareVisual.SetActive(false);
        }

        transform.position = transform.position;
    }


    void Update()
    {
        if (cameraController == null)
        {
            return;
        }


        UpdateDistortion();

        if (isAttacking || isCoolingDown)
        {
            return;
        }

        if (!isPresent)
        {
            CheckForAppearance();
        }
        else
        {
            CheckPlayerWatching();
        }
    }


    void CheckForAppearance()
    {
        checkTimer += Time.deltaTime;

        if (checkTimer >= checkInterval)
        {
            checkTimer = 0f;

            int roll = Random.Range(1, 22);

            Debug.Log("Kloker Appearance Roll: " + roll + " / " + aiLevel);

            if (roll <= aiLevel)
            {
                Appear();
            }
        }
    }


    void Appear()
    {
        if (cameraWaypoints.Length == 0)
        {
            return;
        }

        Waypoints selectedWaypoint =
            cameraWaypoints[Random.Range(0, cameraWaypoints.Length)];

        
        if (selectedWaypoint == null)
        {
            return;
        }

        if (selectedWaypoint.roomIndex < 0 ||
            selectedWaypoint.roomIndex >= cameraController.GetCameraCount())
        {
            Debug.LogWarning("Kloker waypoint has an invalid roomIndex!");
            return;
        }

        currentCameraIndex = selectedWaypoint.roomIndex;

        transform.position = selectedWaypoint.transform.position;

        LookAtCamera(currentCameraIndex);

        ShowKloker();

        isPresent = true;

        watchTimer = 0f;
        disappearTimer = 0f;

        Debug.Log("Kloker appeared on camera: " + currentCameraIndex);
    }


    void CheckPlayerWatching()
    {
        bool watchingKloker =
            cameraController.isCameraOpen &&
            cameraController.GetActiveCamera() == currentCameraIndex;

        if (watchingKloker)
        {
            disappearTimer = 0f;

            watchTimer += Time.deltaTime;

            if (watchTimer >= attackTime)
            {
                StartCoroutine(AttackRoutine());
            }
        }
        else
        {
            watchTimer = 0f;

            disappearTimer += Time.deltaTime;

            if (disappearTimer >= disappearTime)
            {
                Disappear();
            }
        }
    }


    void Disappear()
    {
        HideKloker();

        isPresent = false;

        currentCameraIndex = -1;

        watchTimer = 0f;
        disappearTimer = 0f;

        Debug.Log("Kloker disappeared.");
    }


    void UpdateDistortion()
    {
        float targetStrength = 0f;

        if (cameraController.isCameraOpen)
        {
            int activeCamera = cameraController.GetActiveCamera();

            if (cameraController.IsKlokerCameraDisabled(activeCamera))
            {
                targetStrength = disabledDistortion;
            }
            else if (isPresent && activeCamera == currentCameraIndex)
            {
                targetStrength = visibleDistortion;
            }
        }

        if (Mathf.Abs(targetStrength - appliedDistortion) > 0.01f)
        {
            appliedDistortion = targetStrength;

            if (vhsGlitch != null)
            {
                vhsGlitch.SetKlokerDistortion(targetStrength);
            }
        }
    }


    IEnumerator AttackRoutine()
    {
        isAttacking = true;

        Debug.Log("KLOKER ATTACK!");

        float disableDuration = Random.Range(minDisableTime, maxDisableTime);

        cameraController.DisableKlokerCamera(
            currentCameraIndex,
            disableDuration
        );

        if (jumpscareWaypoint != null)
        {
            transform.position = jumpscareWaypoint.transform.position;
            transform.rotation = jumpscareWaypoint.transform.rotation;
        }
        else
        {
            Debug.LogWarning("Kloker has no jumpscare waypoint assigned!");
        }

        if (klokerAnimator != null)
        {
            klokerAnimator.SetTrigger(jumpscareTrigger);
        }

        if (jumpscareSound != null)
        {
            jumpscareSound.Play();
        }

        if (jumpscareVisual != null)
        {
            jumpscareVisual.SetActive(true);
        }

        yield return new WaitForSeconds(jumpscareDuration);

        if (jumpscareVisual != null)
        {
            jumpscareVisual.SetActive(false);
        }

        Disappear();

        isCoolingDown = true;

        yield return new WaitForSeconds(attackCooldown);

        isCoolingDown = false;
        isAttacking = false;

        checkTimer = 0f;

        Debug.Log("Kloker is ready again.");
    }

    void ShowKloker()
    {
        foreach (Renderer rend in klokerRenderers)
        {
            if (rend != null)
            {
                rend.enabled = true;
            }
        }

        Debug.Log("Kloker model is visible!");
    }

    void HideKloker()
    {
        foreach (Renderer rend in klokerRenderers)
        {
            if (rend != null)
            {
                rend.enabled = false;
            }
        }

        Debug.Log("Kloker model is hidden!");
    }

    //public void SetAILevel(int newLevel)
    //{
    //    aiLevel = Mathf.Clamp(newLevel, 0, 21);

    //    Debug.Log("Kloker AI Level: " + aiLevel);
    //}

    void LookAtCamera(int roomIndex)
    {
        Transform roomCamera = cameraController.GetRoomCamera(roomIndex);

        if (roomCamera == null)
        {
            Debug.LogWarning("Kloker couldn't find the room camera!");
            return;
        }

        Vector3 direction = roomCamera.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
            //transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 180f, 0f);


        }

        Debug.Log("Kloker is looking at camera: " + roomIndex);
    }
}
