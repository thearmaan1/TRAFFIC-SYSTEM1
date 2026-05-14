using UnityEngine;

public class CarController : MonoBehaviour
{
    public float carSpeed = 10f;

    [Header("Waypoints")]
    public Transform[] waypoints;        // Drag waypoint 1, 2, 3 here
    public float waypointRadius = 1.5f;  // How close to reach next waypoint

    private float currentSpeed;
    private bool isAtZebraCrossing = false;
    private int currentWaypointIndex = 0; // Start at waypoint 1

    void Start()
    {
        currentSpeed = carSpeed;
    }

    void Update()
    {
        // ── TRAFFIC LIGHT RULE ──
        if (isAtZebraCrossing)
        {
            if (TrafficLightController.currentLight == "red" ||
                TrafficLightController.currentLight == "yellow")
            {
                currentSpeed = 0f; // STOP at zebra crossing
            }
            else if (TrafficLightController.currentLight == "green")
            {
                currentSpeed = carSpeed; // GO
            }
        }
        else
        {
            currentSpeed = carSpeed; // Not at crossing - always move
        }

        // ── WAYPOINT FOLLOWING ──
        if (waypoints.Length == 0) return; // Safety check

        if (currentSpeed > 0f)
        {
            MoveToWaypoint();
        }
    }

    void MoveToWaypoint()
    {
        // Get current waypoint target
        Transform target = waypoints[currentWaypointIndex];

        // Move car towards waypoint
        Vector3 direction = (target.position - transform.position).normalized;
        transform.position += direction * currentSpeed * Time.deltaTime;

        // Rotate car to face waypoint smoothly
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }

        // Check if car reached the waypoint
        float distance = Vector3.Distance(transform.position, target.position);
        if (distance <= waypointRadius)
        {
            GoToNextWaypoint();
        }
    }

    void GoToNextWaypoint()
    {
        currentWaypointIndex++;

        // If reached last waypoint → go back to waypoint 1
        if (currentWaypointIndex >= waypoints.Length)
        {
            currentWaypointIndex = 0; // Loop back to start
        }
    }

    // Car ENTERS zebra stop zone
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ZebraStopZone"))
        {
            isAtZebraCrossing = true;
        }
    }

    // Car EXITS zebra stop zone
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("ZebraStopZone"))
        {
            isAtZebraCrossing = false;
        }
    }
}