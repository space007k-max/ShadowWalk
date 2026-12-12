using UnityEngine;

public class LightPatrol : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float turnSpeed = 180f;       // поворот при патруле, град/сек
    [SerializeField] private float chaseTurnSpeed = 360f;  // поворот к игроку
    [SerializeField] private float noticeAngleBonus = 20f; // насколько шире конуса замечает
    [SerializeField] private float noticeRadiusBonus = 1f;
    [SerializeField] private float loseDelay = 1.5f;       // сколько ждёт после потери игрока

    private LightSource lightSource;
    private Transform player;
    private int target;
    private bool chasing;
    private float lostTimer;
    private Vector3 lastSeen;

    private void Start()
    {
        lightSource = GetComponent<LightSource>();
        if (lightSource == null)
            Debug.LogWarning("LightPatrol: на объекте нет LightSource, свет не будет следить за игроком");

        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    private void Update()
    {
        UpdateAwareness();

        if (chasing)
        {
            TurnTowards(lastSeen, chaseTurnSpeed);
            return;
        }

        if (points == null || points.Length == 0) return;

        Transform destination = points[target];
        if (destination == null) return;

        TurnTowards(destination.position, turnSpeed);

        transform.position = Vector3.MoveTowards(
            transform.position, destination.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, destination.position) < 0.05f)
            target = (target + 1) % points.Length;
    }

    private void UpdateAwareness()
    {
        if (lightSource == null || player == null) return;

        if (lightSource.CanSeePlayer(noticeAngleBonus, noticeRadiusBonus))
        {
            chasing = true;
            lostTimer = 0f;
            lastSeen = player.position;
        }
        else if (chasing)
        {
            lostTimer += Time.deltaTime;
            if (lostTimer >= loseDelay) chasing = false;
        }
    }

    private void TurnTowards(Vector3 point, float degreesPerSecond)
    {
        Vector2 dir = point - transform.position;
        if (dir.sqrMagnitude < 0.0001f) return;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            Quaternion.Euler(0f, 0f, angle),
            degreesPerSecond * Time.deltaTime);
    }
}