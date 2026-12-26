using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class RolfTrapBehavior : MonoBehaviour
{
    [Header("Starting Route")]
    [SerializeField] private Waypoints startingWaypoint;
    [SerializeField] private Waypoints[] startingRoute;

    [Header("Main Hall Route")]
    [SerializeField] private Waypoints[] mainHallRoute;

    [Header("Long Hallway Routes")]
    [SerializeField] private Waypoints longHallwayWaypoint;
    [SerializeField] private Waypoints[] ventRoute;
    [SerializeField] private Waypoints[] cornerRoute;

    [Header("Office")]
    [SerializeField] private Waypoints officeWaypoint;
    [SerializeField] private Waypoints jumpscareWaypoint;
    [SerializeField] private int officeEntryChance = 30;

    [Header("References")]
    [SerializeField] private CameraController cameraController;
    [SerializeField] private MouseRotation mouseController;

    [Header("AI Settings")]
    [SerializeField] private int aiLevel = 2;
    [SerializeField] private float checkInterval = 5f;

    [Header("Attack Settings")]
    [SerializeField] private int attackChance = 20;
    [SerializeField] private float attackCheckInterval = 1f;
    [SerializeField] public float aggressionCounter = 0;

    [Header("Retreat Settings")]
    [SerializeField] private float retreatCooldown = 3f;

    private Waypoints currentWaypoint;

    private List<Waypoints> activeRoute = new List<Waypoints>();

    private int routeIndex;

    private float moveTimer;
    private float attackTimer;
    private float aiTimer;
    private float retreatTimer;

    private bool isAttacking;
    private bool hasRetreated;

    [SerializeField] private int currentHour = 12;

    [Header("VHS Glitch Script")]
    [SerializeField] private VhsGlitchEffect vhsGlitch;

    [Header("Sound Effects")]
    public AudioClip RolfAppear;
    //public AudioClip RolfJumpscare; 
    //public AudioClip RolfVoice01; 

    [Header("Appear Sound")]
    [SerializeField] private float appearSoundCooldown = 5f;
    private float appearSoundTimer;


    void Start()
    {
        if (startingWaypoint == null)
        {
            Debug.LogError("Rolf has no starting waypoint!");
            return;
        }

        activeRoute.Clear();

        activeRoute.Add(startingWaypoint);

        if (startingRoute != null)
        {
            foreach (Waypoints waypoint in startingRoute)
            {
                if (waypoint != null)
                {
                    activeRoute.Add(waypoint);
                }
            }
        }

        routeIndex = 0;

        MoveToWaypoint(startingWaypoint);

        moveTimer = checkInterval;

        UpdateAILevel();
    }


    void Update()
    {
        if (currentWaypoint == null || cameraController == null)
        {
            return;
        }

        if (cameraController.overLoading)
        {
            aggressionCounter += 1f;

            cameraController.overLoading = false; 
        }
        if (cameraController.repairCams)
        {
            aggressionCounter += 0.5f;

            cameraController.repairCams = false; 
        }

        aiTimer += Time.deltaTime;

        if (appearSoundTimer > 0f)
        {
            appearSoundTimer -= Time.deltaTime;
        }

        if (aiTimer >= 180f)
        {
            UpdateAILevel();
            aiTimer = 0f;
        }

        if (currentWaypoint.isOffice)
        {
            if (!isAttacking)
            {
                StartAttackEncounter();
            }

            AttackEncounter();
            return;
        }

        if (cameraController.IsRoomOverloading(currentWaypoint.roomIndex))
        {
            if (!hasRetreated)
            {
                Retreat(true);
                hasRetreated = true;
            }

            return;
        }

        hasRetreated = false;

        if (retreatTimer > 0f)
        {
            retreatTimer -= Time.deltaTime;
            return;
        }

        moveTimer -= Time.deltaTime;

        if (moveTimer <= 0f)
        {
            moveTimer = checkInterval;

            OpportunityMovement();
        }
    }
    void MoveToWaypoint(Waypoints waypoint)
    {
        if (waypoint == null)
        {
            return;
        }

        currentWaypoint = waypoint;

        transform.position = waypoint.transform.position;

        if (cameraController.isCameraOpen && vhsGlitch != null)
        {
            vhsGlitch.TriggerGlitch();
        }

        if (cameraController.isCameraOpen && cameraController.GetActiveCamera() == waypoint.roomIndex)
        {
            PlayAppearSound();
        }

        Debug.Log("Rolf entered: " + waypoint.name);

        Transform roomCamera =
            cameraController.GetRoomCamera(waypoint.roomIndex);

        if (roomCamera == null)
        {
            Debug.LogWarning("Rolf couldn't find the camera!");
            return;
        }

        Vector3 direction = roomCamera.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation =
                Quaternion.LookRotation(direction) *
                Quaternion.Euler(0f, 180f, 0f);
        }
    }


    void OpportunityMovement()
    {
        int roll = Random.Range(1, 21);

        Debug.Log("Rolf Movement Roll: " + roll + " / " + aiLevel);

        if (roll <= aiLevel)
        {
            MoveForward();
        }
    }


    void MoveForward()
    {
        if (currentWaypoint.isOuterArcade)
        {
            ChooseOuterArcadeRoute();
            return;
        }

        if (currentWaypoint.isLongHallway)
        {
            ChooseLongHallwayRoute();
            return;
        }

        if (currentWaypoint.isOutsideOffice)
        {
            AttemptOfficeEntry();
            return;
        }
        AdvanceAlongRoute();
    }

    void ChooseOuterArcadeRoute()
    {
        Debug.Log("Rolf is choosing a route at Outer Arcade.");

        activeRoute.Clear();

        activeRoute.Add(currentWaypoint);

        routeIndex = 0;

        int choice = Random.Range(0, 4);

        if (choice == 0 && aggressionCounter >= 2)
        {
            Debug.Log("Rolf chose the MAIN HALL route.");

            AddRoute(mainHallRoute);
        }
        else
        {
            Debug.Log("Rolf chose the LONG HALLWAY route.");

            if (longHallwayWaypoint == null)
            {
                Debug.LogError("Long Hallway waypoint is missing!");
                return;
            }

            activeRoute.Add(longHallwayWaypoint);
        }

        AdvanceAlongRoute();
    }


    void ChooseLongHallwayRoute()
    {
        while (activeRoute.Count > routeIndex + 1)
        {
            activeRoute.RemoveAt(activeRoute.Count - 1);
        }

        Debug.Log("Rolf is choosing a route through the Long Hallway.");

        int choice = Random.Range(0, 4);

        if (choice == 0 && aggressionCounter >= 4)
        {
            Debug.Log("Rolf chose the VENT route.");

            AddRoute(ventRoute);
        }
        else
        {
            Debug.Log("Rolf chose the HALLWAY CORNER route.");

            AddRoute(cornerRoute);
        }

        AdvanceAlongRoute();
    }


    void AddRoute(Waypoints[] route)
    {
        if (route == null || route.Length == 0)
        {
            Debug.LogWarning("Rolf's selected route is empty!");
            return;
        }

        foreach (Waypoints waypoint in route)
        {
            if (waypoint != null)
            {
                activeRoute.Add(waypoint);
            }
        }
    }
    void AdvanceAlongRoute()
    {
        if (routeIndex + 1 >= activeRoute.Count)
        {
            Debug.Log("Rolf has reached the end of his current route.");
            return;
        }

        routeIndex++;

        MoveToWaypoint(activeRoute[routeIndex]);
    }
    void AttemptOfficeEntry()
    {
        int roll = Random.Range(1, 101);

        Debug.Log("Rolf Office Roll: " + roll + " / " + officeEntryChance);

        if (roll <= officeEntryChance)
        {
            if (officeWaypoint == null)
            {
                Debug.LogError("Office waypoint is missing!");
                return;
            }

            Debug.Log("Rolf successfully entered the office!");

            MoveToWaypoint(officeWaypoint);
        }
        else
        {
            Debug.Log("Rolf failed to enter the office!");

            ReturnToOuterArcade();
        }
    }
    void ReturnToOuterArcade()
    {
        // Reset his route.
        activeRoute.Clear();

        activeRoute.Add(startingRoute[startingRoute.Length - 1]);

        routeIndex = 0;

        // Return to Outer Arcade.
        MoveToWaypoint(activeRoute[0]);

        isAttacking = false;

        Debug.Log("Rolf returned to Outer Arcade!");
    }
    void Retreat(bool causedByFlash)
    {
        Debug.Log("Rolf is retreating!");

        isAttacking = false;

        if (routeIndex <= 0)
        {
            Debug.Log("Rolf is already at the beginning of his route.");
            return;
        }

        routeIndex--;

        Waypoints retreatWaypoint = activeRoute[routeIndex];

        if (retreatWaypoint == null || retreatWaypoint.isOffice)
        {
            Debug.LogWarning("Invalid retreat waypoint!");
            return;
        }

        MoveToWaypoint(retreatWaypoint);

        if (retreatWaypoint.isOuterArcade)
        {
            Debug.Log("Rolf reached Outer Arcade after being flashed!");

            activeRoute.Clear();
            activeRoute.Add(retreatWaypoint);

            routeIndex = 0;
        }

        if (causedByFlash)
        {
            retreatTimer = retreatCooldown;

            Debug.Log("Rolf was flashed and must wait before advancing.");
        }
    }
    void StartAttackEncounter()
    {
        if (isAttacking)
        {
            return;
        }

        isAttacking = true;

        attackTimer = attackCheckInterval;

        Debug.Log("Rolf has started an Attack Encounter!");
    }


    void AttackEncounter()
    {
        attackTimer -= Time.deltaTime;

        if (attackTimer > 0f)
        {
            return;
        }

        attackTimer = attackCheckInterval;

        int roll = Random.Range(1, 101);

        Debug.Log(
            "Rolf Attack Roll: " + roll +
            " / " + attackChance
        );

        if (roll <= attackChance)
        {
            AttackSucceeded();
        }
        else
        {
            Debug.Log("Rolf failed his attack attempt!");
        }
    }


    void AttackSucceeded()
    {
        isAttacking = false;

        cameraController.CloseCameras();

        Debug.Log("ROLF ATTACK SUCCEEDED!");

        if (jumpscareWaypoint == null)
        {
            Debug.LogError("Rolf has no jumpscare waypoint!");
            return;
        }

        transform.SetPositionAndRotation(
            jumpscareWaypoint.transform.position,
            jumpscareWaypoint.transform.rotation
        );

        currentWaypoint = jumpscareWaypoint;

        if (mouseController != null)
        {
            mouseController.enabled = false;
        }

        StartCoroutine(JumpscareLookRoutine());

        Debug.Log("Rolf teleported to the jumpscare waypoint!");
    }


    IEnumerator JumpscareLookRoutine()
    {
        if (mouseController == null ||
            mouseController.cameraTransform == null)
        {
            yield break;
        }

        Transform camTransform = mouseController.cameraTransform;

        Vector3 targetDirection =
            transform.position - camTransform.position;

        targetDirection.y = 0f;

        Quaternion startRotation = camTransform.rotation;

        Quaternion targetRotation =
            Quaternion.LookRotation(targetDirection);

        float duration = 0.2f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / duration;

            camTransform.rotation =
                Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        camTransform.rotation = targetRotation;

        // Trigger jumpscare animation/audio here.
    }
    private void OnEnable()
    {
        if (cameraController != null)
        {
            cameraController.OnCameraChanged += HandleCameraChanged;
        }
    }

    private void OnDisable()
    {
        if (cameraController != null)
        {
            cameraController.OnCameraChanged -= HandleCameraChanged;
        }
    }

    private void HandleCameraChanged(int cameraIndex)
    {
        if (currentWaypoint == null)
        {
            return;
        } 

        if (currentWaypoint.roomIndex == cameraIndex)
        {
            PlayAppearSound();   
        }
    }

    private void PlayAppearSound()
    {
        if (RolfAppear == null || appearSoundTimer > 0f)
        {
            return;
        }

        SoundFXScript.Instance.PlaySoundEffect(RolfAppear, 1f);

        appearSoundTimer = appearSoundCooldown;
    }
    public void SetHour(int hour)
    {
        currentHour = hour;

        UpdateAILevel();
    }


    void UpdateAILevel()
    {
        if (aiTimer >= 180f)
        {
            aiLevel = 5;
        }
        else
        {
            aiLevel = 2;
        }

        Debug.Log("Rolf AI Level: " + aiLevel);
    }
}

