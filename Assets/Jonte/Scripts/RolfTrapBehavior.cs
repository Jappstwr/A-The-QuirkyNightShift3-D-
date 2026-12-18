using System.Collections.Generic;
using UnityEngine;


public class RolfTrapBehavior : MonoBehaviour
{
    [System.Serializable]
    public class RolfWaypoint
    {
        public Transform waypoint;

        public string roomName;

        public bool isOffice;
    }

    
    [Header("Waypoints")]
    [SerializeField] private Waypoints startingWaypoint;

    [Header("References")]
    [SerializeField] private CameraController cameraController;

    [Header("AI Settings")]
    [SerializeField] private int aiLevel = 2;
    [SerializeField] private float checkInterval = 5f;

    private Waypoints currentWaypoint;
    private Waypoints previousWaypoint;

    [SerializeField] private float moveTimer;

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

        if (cameraController.IsRoomOverloading(currentWaypoint.roomIndex))
        {
            Retreat();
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
            return;

        previousWaypoint = currentWaypoint;
        currentWaypoint = waypoint;

        transform.position = waypoint.transform.position;

        Debug.Log("Rolf entered: " + waypoint.name);
        Debug.Log("Waypoint camera index: " + waypoint.roomIndex);

        Transform roomCamera = cameraController.GetRoomCamera(waypoint.roomIndex);

        if (roomCamera == null)
        {
            Debug.LogWarning("Rolf couldn't find the camera!");
            return;
        }

        Debug.Log("Found camera: " + roomCamera.name);
        Debug.Log("Camera position: " + roomCamera.position);

        Vector3 direction = roomCamera.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            //transform.rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 180f, 0f);

            Debug.Log("Rolf successfully rotated!");
        }
        else
        {
            Debug.LogWarning("Camera and Rolf are at almost the same position!");
        }

        //if (waypoint == null)
        //    return;

        //previousWaypoint = currentWaypoint;
        //currentWaypoint = waypoint;

        //transform.position = waypoint.transform.position;

        //Transform roomCamera = cameraController.GetRoomCamera(waypoint.roomIndex);


        //if (roomCamera != null)
        //{
        //    Vector3 direction = roomCamera.position - transform.position;

        //    direction.y = 0f;

        //    if (direction.sqrMagnitude > 0.01f)
        //    {
        //        transform.rotation = Quaternion.LookRotation(direction);
        //    }
        //}

        //Debug.Log("Rolf moved to: " + waypoint.name);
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
            {
                continue;
            }

            if (waypoint.isOffice)
            {
                continue;
            }

            if (waypoint == currentWaypoint)
            {
                continue;
            }

            available.Add(waypoint);
        }

        if (available.Count == 0)
        {
            return;
        }

        int choice = Random.Range(0, available.Count);

        MoveToWaypoint(available[choice]);
    }


    void Retreat()
    {
        Debug.Log("Rolf is retreating! Room overloaded!");

        List<Waypoints> available = new List<Waypoints>();

        foreach (Waypoints waypoint in currentWaypoint.connectedWaypoints)
        {
            if (waypoint == null)
            {
                continue;
            }

            if (waypoint.isOffice)
            {
                continue;
            }

            if (waypoint == currentWaypoint)
            {
                continue;
            }

            available.Add(waypoint);
        }

        if (available.Count == 0)
        {
            Debug.LogWarning("Rolf has nowhere to retreat!");
            {
                return;
            }
        }

        if (previousWaypoint != null &&
            available.Contains(previousWaypoint))
        {
            MoveToWaypoint(previousWaypoint);
            {
                return;
            }
        }

        int choice = Random.Range(0, available.Count);

        MoveToWaypoint(available[choice]);
    }


    public void SetHour(int hour)
    {
        currentHour = hour;

        UpdateAILevel();
    }


    void UpdateAILevel()
    {
        if (currentHour >= 3 && currentHour < 6)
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

