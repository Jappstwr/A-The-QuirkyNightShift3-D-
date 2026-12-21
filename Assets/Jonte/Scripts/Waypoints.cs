using UnityEngine;

public class Waypoints : MonoBehaviour
{
    [Header("Room Information")]
    [Tooltip("Camera index this waypoint belongs to")]
    public int roomIndex;

    public string roomLayer;

    //[Header("Connections")]
    //public Waypoints[] connectedWaypoints;

    [Header("Waypoint Type")]
    public bool isDoorWaypoint;
    public bool isNormalWaypoint;

    [Header("Special Locations")]
    public bool isLongHallway;
    public bool isOuterArcade;
    public bool isMainHall;
    public bool isOutsideOffice;
    public bool isOffice;
    public bool isJumpscare; 
}
