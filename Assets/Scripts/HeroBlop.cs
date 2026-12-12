using UnityEngine;

public class HeroBlob : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private float pulseAmount = 0.06f;
    [SerializeField] private float pulseSpeed = 2.5f;
    [SerializeField] private float stretchAmount = 0.35f;
    [SerializeField] private float maxSpeed = 4f;
    [SerializeField] private float smooth = 10f;

    private Vector3 baseScale;

    private void Start()
    {
        baseScale = transform.localScale;
        if (body == null) body = GetComponentInParent<Rigidbody2D>();
        if (body == null) Debug.LogWarning("HeroBlob: Rigidbody2D не найден");
    }

    private void Update()
    {
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

        Vector2 velocity = body != null ? body.linearVelocity : Vector2.zero;
        float move = Mathf.Clamp01(velocity.magnitude / maxSpeed);

        Vector3 target = new Vector3(
            baseScale.x * pulse * (1f + stretchAmount * move),
            baseScale.y * pulse * (1f - stretchAmount * 0.5f * move),
            baseScale.z * pulse);
        transform.localScale = Vector3.Lerp(transform.localScale, target, smooth * Time.deltaTime);

        if (move > 0.05f)
        {
            float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Slerp(
                transform.rotation, Quaternion.Euler(0f, 0f, angle), smooth * Time.deltaTime);
        }
    }
}