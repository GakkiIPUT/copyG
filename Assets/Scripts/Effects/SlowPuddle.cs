using UnityEngine;
using System.Collections;

[DisallowMultipleComponent]
public class SlowPuddle : MonoBehaviour
{
    [Header("設定")]
    [Range(0f, 1f)] public float slowMultiplier = 0.5f; // 速度に掛ける倍率
    public float lifeTime = 0f;                          // 0以下で永続
    public float applyInterval = 0.25f;                  // 再適用間隔。解除型でないため小さめでOK
    public float debuffDuration = 0f;                    // 0以下で永続デバフ（推奨は短時間）

    [Header("見た目")]
    public SpriteRenderer spriteRenderer;
    public bool stickToGroundPlane = true;
    public float randomScaleJitter = 0.0f;

    private bool _running;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (randomScaleJitter > 0f)
        {
            float j = 1f + Random.Range(-randomScaleJitter, randomScaleJitter);
            transform.localScale = transform.localScale * j;
        }

        if (stickToGroundPlane)
        {
            var p = transform.position;
            p.y = 0f;
            transform.position = p;
        }
    }

    private void OnEnable()
    {
        if (!_running)
        {
            _running = true;
            StartCoroutine(ApplyLoop());
            if (lifeTime > 0f) StartCoroutine(DespawnAfter(lifeTime));
        }
    }

    private IEnumerator ApplyLoop()
    {
        var wait = new WaitForSeconds(Mathf.Max(0.05f, applyInterval));
        while (true)
        {
            ApplySlow();
            yield return wait;
        }
    }

    private void ApplySlow()
    {
        float radius = 0.6f * transform.localScale.x;
        Vector2 center = new Vector2(transform.position.x, transform.position.z);
        float r2 = radius * radius;

        var advs = AdventurerRegistry.All;
        for (int i = 0; i < advs.Count; i++)
        {
            var a = advs[i];
            if (a == null) continue;
            var hp = a.GetComponent<AdventurerHealth>();
            if (hp == null || hp.IsDead) continue;

            Vector2 pos = new Vector2(a.transform.position.x, a.transform.position.z);
            if ((pos - center).sqrMagnitude > r2) continue;

            // 冒険者コントローラ側のAPIでスローを適用
            a.ApplyMoveSpeedDebuff(slowMultiplier, debuffDuration);
        }
    }

    private IEnumerator DespawnAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        Destroy(gameObject);
    }
}