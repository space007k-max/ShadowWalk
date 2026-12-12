using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightSource : MonoBehaviour
{
    [SerializeField] private float radius = 5f;
    [SerializeField, Range(10f, 180f)] private float angle = 60f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private bool lethal = false;
    [SerializeField] private float damagePerSecond = 0.4f;
    [SerializeField] private float lethalDelay = 0.3f;
    [SerializeField] private Color normalColor = Color.white;

    [Header("«вук тревоги")]
    [SerializeField] private AudioClip alertClip;
    [SerializeField] private float alertCooldown = 2f;

    public bool IsAlert { get; private set; }

    private Transform player;
    private ShadowMeter meter;
    private float litTime;
    private bool wasLit;
    private float lastAlertTime = -999f;

    private void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
            meter = playerObject.GetComponent<ShadowMeter>();
        }
        else Debug.LogWarning("LightSource: игрок с тегом Player не найден");

        ApplyLightSettings();
    }

    private void OnValidate()
    {
        ApplyLightSettings();
    }

    private void ApplyLightSettings()
    {
        Light2D light2D = GetComponent<Light2D>();
        if (light2D == null) return;

        light2D.pointLightOuterRadius = radius;
        light2D.pointLightOuterAngle = angle;
        light2D.pointLightInnerAngle = angle * 0.5f;
        light2D.color = lethal ? Color.red : normalColor;
    }

    // Ѕонусы нужны патрульному свету, чтобы замечать игрока чуть раньше,
    // чем тот попадЄт в видимый конус. Ѕез параметров работает как обычно.
    public bool CanSeePlayer(float angleBonus = 0f, float radiusBonus = 0f)
    {
        if (player == null) return false;

        Vector2 toPlayer = player.position - transform.position;
        float distance = toPlayer.magnitude;

        if (distance > radius + radiusBonus) return false;

        float angleToPlayer = Vector2.Angle(transform.up, toPlayer);
        if (angleToPlayer > (angle + angleBonus) / 2f) return false;

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position, toPlayer.normalized, distance, obstacleMask);
        return hit.collider == null;
    }

    private void Update()
    {
        if (player == null) return;

        bool lit = CanSeePlayer();
        IsAlert = lit;
        Debug.DrawLine(transform.position, player.position,
                       lit ? Color.red : Color.green);

        // писк только в момент, когда лампа увидела игрока
        if (lit && !wasLit && Time.time - lastAlertTime >= alertCooldown)
        {
            lastAlertTime = Time.time;
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySfx(alertClip);
        }
        wasLit = lit;

        if (!lit || meter == null)
        {
            litTime = 0f;
            return;
        }

        if (lethal)
        {
            meter.MarkLit();
            litTime += Time.deltaTime;
            if (litTime >= lethalDelay) meter.Die();
        }
        else meter.AddExposure(damagePerSecond * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 edgeA = Quaternion.Euler(0, 0, angle / 2f) * transform.up * radius;
        Vector3 edgeB = Quaternion.Euler(0, 0, -angle / 2f) * transform.up * radius;
        Gizmos.DrawLine(transform.position, transform.position + edgeA);
        Gizmos.DrawLine(transform.position, transform.position + edgeB);
    }
}