using UnityEngine;

public class LightRotator : MonoBehaviour
{
    [SerializeField] private float speed = 30f;
    [SerializeField] private bool swing = false;
    [SerializeField] private float swingAngle = 45f;
    [SerializeField] private float swingSpeed = 1f;

    private float startZ;

    private void Start()
    {
        startZ = transform.eulerAngles.z;
    }

    private void Update()
    {
        if (swing)
        {
            float offset = Mathf.Sin(Time.timeSinceLevelLoad * swingSpeed) * swingAngle;
            transform.rotation = Quaternion.Euler(0f, 0f, startZ + offset);
        }
        else
        {
            transform.Rotate(0f, 0f, speed * Time.deltaTime);
        }
    }
}
