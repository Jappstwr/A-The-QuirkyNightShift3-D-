using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class RolfTrapBehavior : MonoBehaviour
{
    [Header("Waypoints")]
    [SerializeField] private Waypoints startingWaypoint;
    [SerializeField] private Waypoints jumpscareWaypoint;

    [Header("References")]
    [SerializeField] private CameraController cameraController;
    [SerializeField] private MouseRotation mouseController; 

    [Header("AI Settings")]
    [SerializeField] private int aiLevel = 2;
    [SerializeField] private float checkInterval = 5f;

    [Header("Attack Settings")]
    [SerializeField] private int attackChance = 20;
    [SerializeField] private float attackCheckInterval = 1f;

    private Waypoints currentWaypoint;
    private Waypoints previousWaypoint;

    [SerializeField] private float moveTimer;
    private float attackTimer;

    [SerializeField] private float aiTimer = 0f;

    private bool isAttacking;
    private bool hasRetreated;

    [SerializeField] private int currentHour = 12;


    void Start()
    {
        if (startingWaypoint == null)
        {
            Debug.LogError("Rolf has no starting waypoint!");
            return;
        }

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

        aiTimer += Time.deltaTime;

        if (aiTimer >= 180f)
        {
            aiTimer = 0f;
            UpdateAILevel();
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
                Retreat();
                hasRetreated = true;
            }

            return;
        }

        hasRetreated = false;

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
            return;

        previousWaypoint = currentWaypoint;
        currentWaypoint = waypoint;

        transform.position = waypoint.transform.position;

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

        Debug.Log("Rolf Roll: " + roll + " / " + aiLevel);

        if (roll <= aiLevel)
        {
            MoveForward();
        }
    }


    void MoveForward()
    {
        List<Waypoints> available = new List<Waypoints>();

        foreach (Waypoints waypoint in currentWaypoint.connectedWaypoints)
        {
            if (waypoint == null)
                continue;

            if (waypoint == currentWaypoint)
                continue;

            if (waypoint == previousWaypoint)
                continue;

            available.Add(waypoint);
        }

        if (available.Count == 0)
        {
            Debug.Log("Rolf has nowhere forward to move and waits in: " + currentWaypoint.name);
            return;
        }

        int choice = Random.Range(0, available.Count);

        MoveToWaypoint(available[choice]);
    }


    void Retreat()
    {
        Debug.Log("Rolf is retreating! Room overloaded!");

        isAttacking = false;

        List<Waypoints> available = new List<Waypoints>();

        foreach (Waypoints waypoint in currentWaypoint.connectedWaypoints)
        {
            if (waypoint == null)
                continue;

            if (waypoint.isOffice)
                continue;

            if (waypoint == currentWaypoint)
                continue;

            if (waypoint == previousWaypoint)
                continue;

            available.Add(waypoint);
        }

        if (available.Count == 0)
        {
            foreach (Waypoints waypoint in currentWaypoint.connectedWaypoints)
            {
                if (waypoint == null)
                    continue;

                if (waypoint.isOffice)
                    continue;

                if (waypoint == currentWaypoint)
                    continue;

                available.Add(waypoint);
            }
        }

        if (available.Count == 0)
        {
            Debug.LogWarning("Rolf has nowhere to retreat!");
            return;
        }

        int choice = Random.Range(0, available.Count);

        MoveToWaypoint(available[choice]);
    }


    void StartAttackEncounter()
    {
        if (isAttacking)
        {
            return;
        }

        isAttacking = true;

        attackTimer = attackCheckInterval;

        Debug.Log("Rolf has started an Attack Encounter in the Office!");
    }


    void AttackEncounter()
    {
        attackTimer -= Time.deltaTime;

        if (attackTimer > 0f)
            return;

        attackTimer = attackCheckInterval;

        int roll = Random.Range(1, 101);

        Debug.Log("Rolf Attack Roll: " +
                  roll + " / " + attackChance);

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
        if (mouseController == null || mouseController.cameraTransform == null)
            yield break;

        Transform camTransform = mouseController.cameraTransform;

        Vector3 targetDirection = (transform.position - camTransform.position);
        targetDirection.y = 0f; 

        Quaternion startRotation = camTransform.rotation;
        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);

        float duration = 0.2f; 
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            camTransform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);
            yield return null;
        }

        camTransform.rotation = targetRotation;

        // TODO: Trigger your jumpscare animation / audio / Load Game Over scene here
        // Invoke("LoadGameOver", 2f); 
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

