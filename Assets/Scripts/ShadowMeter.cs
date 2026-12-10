using UnityEngine;
using UnityEngine.SceneManagement;

public class ShadowMeter : MonoBehaviour
{
    [SerializeField] private float recoveryRate = 0.25f;
    [SerializeField] private Color dangerColor = Color.red;
    [SerializeField] private Renderer body;   // сюда перетащить Model

    private Material bodyMaterial;
    private Color baseColor;
    private float exposure;
    private bool litThisFrame;
    private bool isDead;

    public float Exposure => exposure;

    private bool LevelFinished =>
        LevelManager.Instance != null && LevelManager.Instance.IsFinished;

    private void Awake()
    {
        if (body != null)
        {
            bodyMaterial = body.material;
            baseColor = bodyMaterial.color;
        }
        else Debug.LogWarning("ShadowMeter: поле Body не заполнено");
    }

    public void AddExposure(float amount)
    {
        if (isDead || LevelFinished) return;

        litThisFrame = true;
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

        litThisFrame = false;

        if (bodyMaterial != null)
            bodyMaterial.color = Color.Lerp(baseColor, dangerColor, exposure);
    }
}