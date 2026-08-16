using UnityEngine;

public class WayPoints : MonoBehaviour
{
    [SerializeField] GameObject[] Waypoints;
    int currentWaypointIndex = 0;
    [SerializeField] float Speed = 2f;

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, Waypoints[currentWaypointIndex].transform.position, Speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, Waypoints[currentWaypointIndex].transform.position) < 0.01f)
        {
            currentWaypointIndex++;
            if (currentWaypointIndex >= Waypoints.Length)
                currentWaypointIndex = 0;
        }
    }
}
