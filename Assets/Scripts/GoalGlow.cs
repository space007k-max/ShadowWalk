using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GoalGlow : MonoBehaviour
{
    [SerializeField] private float baseIntensity = 1f;
    [SerializeField] private float amount = 0.25f;
    [SerializeField] private float speed = 2f;

    private Light2D glow;

    private void Awake()
    {
        glow = GetComponent<Light2D>();
        if (glow == null) Debug.LogWarning("GoalGlow: Light2D не найден");
    }

    private void Update()
    {
        if (glow != null)
            glow.intensity = baseIntensity + Mathf.Sin(Time.time * speed) * amount;
    }
}
