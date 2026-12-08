using UnityEngine;

public class LightPatrol : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    [SerializeField] private float speed = 2f;

    private int target;

    private void Update()
    {
        if (points == null || points.Length == 0) return;

        Transform destination = points[target];
        if (destination == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position, destination.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, destination.position) < 0.05f)
            target = (target + 1) % points.Length;
    }
}