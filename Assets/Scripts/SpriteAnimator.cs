using UnityEngine;

public class SpriteAnimator : MonoBehaviour
{
    [SerializeField] private SpriteRenderer target;
    [SerializeField] private Sprite[] idleFrames;
    [SerializeField] private Sprite[] alertFrames;     // необязательно
    [SerializeField] private LightSource lamp;         // необязательно
    [SerializeField] private float fps = 8f;
    [SerializeField] private Vector2 pauseBetweenLoops = Vector2.zero; // для моргания

    private Sprite[] current;
    private int index;
    private float timer;
    private float wait;

    private void Awake()
    {
        if (target == null) target = GetComponent<SpriteRenderer>();
        if (target == null) Debug.LogWarning("SpriteAnimator: SpriteRenderer не найден");
    }

    private void Update()
    {
        if (target == null) return;

        bool alert = lamp != null && lamp.IsAlert
                     && alertFrames != null && alertFrames.Length > 0;
        Sprite[] frames = alert ? alertFrames : idleFrames;
        if (frames == null || frames.Length == 0) return;

        if (frames != current)
        {
            current = frames;
            index = 0;
            timer = 0f;
            wait = 0f;
            target.sprite = frames[0];
        }

        if (wait > 0f)
        {
            wait -= Time.deltaTime;
            return;
        }

        float step = 1f / Mathf.Max(fps, 0.01f);
        timer += Time.deltaTime;
        if (timer < step) return;
        timer -= step;

        index++;
        if (index >= frames.Length)
        {
            index = 0;
            wait = Random.Range(pauseBetweenLoops.x, pauseBetweenLoops.y);
        }
        target.sprite = frames[index];
    }
}