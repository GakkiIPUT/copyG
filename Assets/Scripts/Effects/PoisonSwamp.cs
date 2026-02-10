using UnityEngine;
using System.Collections;

[DisallowMultipleComponent]
public class PoisonSwamp : MonoBehaviour
{
    [Header("設定")]
    public float lifeTime = 0f;                 // 0以下で永続
    public int damagePerTick = 5;
    public float tickInterval = 1f;

    [Header("見た目")]
    [Tooltip("SpriteRenderer（任意）。未設定でも動作します。")]
    public SpriteRenderer spriteRenderer;
    [Tooltip("自動でY=0に固定する（地面に貼り付ける）。")]
    public bool stickToGroundPlane = true;
    [Tooltip("生成時にサイズをランダム微調整する量（0で無効）。")]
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
            StartCoroutine(TickLoop());
            if (lifeTime > 0f) StartCoroutine(DespawnAfter(lifeTime));
        }
    }

    private IEnumerator TickLoop()
    {
        var wait = new WaitForSeconds(Mathf.Max(0.01f, tickInterval));
        while (true)
        {
            ApplyDamageTick();
            yield return wait;
        }
    }

    private void ApplyDamageTick()
    {
        // 毒沼の当たり判定はトリガーCollider推奨だが、
        // ヒット対象を簡易に探すため半径内を検索
        float radius = 0.6f * transform.localScale.x; // プレハブの見た目に応じて調整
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

            hp.TakeDamage(damagePerTick);
        }
    }

    private IEnumerator DespawnAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        Destroy(gameObject);
    }
}