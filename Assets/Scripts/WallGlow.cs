using UnityEngine;

public class WallGlow : MonoBehaviour
{
    [SerializeField] private Transform face;   // объект Face
    [SerializeField] private Color glowColor = new Color(0.45f, 0.55f, 0.7f);
    [SerializeField] private float maxDistance = 3f;
    [SerializeField, Range(0f, 1f)] private float strength = 0.35f;

    private SpriteRenderer[] parts;
    private Color[] baseColors;
    private Transform player;
    private ShadowMeter meter;

    private void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            meter = p.GetComponent<ShadowMeter>();
        }

        if (face == null)
        {
            Debug.LogWarning("WallGlow: поле Face не заполнено");
            return;
        }

        parts = face.GetComponentsInChildren<SpriteRenderer>();
        baseColors = new Color[parts.Length];
        for (int i = 0; i < parts.Length; i++)
            baseColors[i] = parts[i].color;
    }

    private void LateUpdate()
    {
        //Debug.Log("Glow = " + (meter != null ? meter.Glow.ToString("F2") : "meter null") + " parts = " + (parts != null ? parts.Length : -1));
        if (player == null || meter == null || parts == null) return;

        for (int i = 0; i < parts.Length; i++)
        {
            float d = Vector2.Distance(parts[i].transform.position, player.position);
            float k = Mathf.Clamp01(1f - d / maxDistance) * meter.Glow * strength;
            parts[i].color = Color.Lerp(baseColors[i], glowColor, k);
        }
    }
}