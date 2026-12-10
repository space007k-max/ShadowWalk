using UnityEngine;
using UnityEngine.UI;

public class ShadowBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private Image fillImage;
    [SerializeField] private Color safeColor = Color.white;
    [SerializeField] private Color dangerColor = Color.red;

    private ShadowMeter meter;

    private void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
            meter = playerObject.GetComponent<ShadowMeter>();

        if (meter == null)
            Debug.LogWarning("ShadowBar: ShadowMeter на игроке не найден");
        if (slider == null)
            Debug.LogWarning("ShadowBar: поле Slider не заполнено");
    }

    private void Update()
    {
        if (meter == null || slider == null) return;

        slider.value = meter.Exposure;

        if (fillImage != null)
            fillImage.color = Color.Lerp(safeColor, dangerColor, meter.Exposure);
    }
}
