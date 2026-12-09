using UnityEngine;
using UnityEngine.SceneManagement;

public class ShadowMeter : MonoBehaviour
{
    [SerializeField] private float recoveryRate = 0.25f;
    [SerializeField] private Color dangerColor = Color.red;

    private SpriteRenderer sprite;
    private Color baseColor;
    private float exposure;
    private bool litThisFrame;
    private bool isDead;

    public float Exposure => exposure;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        if (sprite != null) baseColor = sprite.color;
    }

    public void AddExposure(float amount)
    {
        if (isDead) return;
        if (LevelManager.Instance != null && LevelManager.Instance.IsFinished) return;

        litThisFrame = true;
        exposure = Mathf.Clamp01(exposure + amount);

        if (exposure >= 1f) Die();
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void LateUpdate()
    {
        if (!litThisFrame)
            exposure = Mathf.Clamp01(exposure - recoveryRate * Time.deltaTime);

        litThisFrame = false;

        if (sprite != null)
            sprite.color = Color.Lerp(baseColor, dangerColor, exposure);
    }
}

