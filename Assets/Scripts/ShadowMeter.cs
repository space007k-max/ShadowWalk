using UnityEngine;
using UnityEngine.SceneManagement;

public class ShadowMeter : MonoBehaviour
{
    [SerializeField] private float recoveryRate = 0.25f;
    [SerializeField] private Color shadowColor = new Color(0.03f, 0.03f, 0.05f);
    [SerializeField] private Color litColor = new Color(0.7f, 0.78f, 0.9f);
    [SerializeField] private Color dangerColor = Color.red;
    [SerializeField] private float glowSpeed = 5f;
    [SerializeField] private Renderer body;   // сюда Model

    private Material bodyMaterial;
    private float exposure;
    private float glow;
    private bool litThisFrame;
    private bool isDead;

    public float Exposure => exposure;
    public float Glow => glow;

    private bool LevelFinished =>
        LevelManager.Instance != null && LevelManager.Instance.IsFinished;

    private void Awake()
    {
        if (body != null) bodyMaterial = body.material;
        else Debug.LogWarning("ShadowMeter: поле Body не заполнено");
    }

    public void MarkLit()
    {
        litThisFrame = true;
    }

    public void AddExposure(float amount)
    {
        if (isDead || LevelFinished) return;

        MarkLit();
        exposure = Mathf.Clamp01(exposure + amount);

        if (exposure >= 1f) Die();
    }

    public void Die()
    {
        if (isDead || LevelFinished) return;

        isDead = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void LateUpdate()
    {
        if (!litThisFrame)
            exposure = Mathf.Clamp01(exposure - recoveryRate * Time.deltaTime);

        glow = Mathf.MoveTowards(glow, litThisFrame ? 1f : 0f, glowSpeed * Time.deltaTime);
        litThisFrame = false;

        if (bodyMaterial != null)
        {
            Color c = Color.Lerp(shadowColor, litColor, glow);
            bodyMaterial.color = Color.Lerp(c, dangerColor, exposure);
        }
    }
}