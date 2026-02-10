using UnityEngine;
using System.Collections;

[RequireComponent(typeof(MonsterController))]
public class MonsterAliveAura : MonoBehaviour
{
    [Header("Override (空なら MonsterData を使用)")]
    public float radiusOverride = -1f;
    public float intervalOverride = -1f;
    public int healAmountOverride = int.MinValue;
    public int repeatCountOverride = int.MinValue; // 0以下で無限

    private MonsterController _ctrl;
    private Coroutine _loop;

    private float Radius => (radiusOverride >= 0f) ? radiusOverride : _ctrl.monsterData.aliveEffectCircle;
    private float Interval => (intervalOverride > 0f) ? intervalOverride : _ctrl.monsterData.aliveHealInterval;
    private int HealAmt => (healAmountOverride != int.MinValue) ? healAmountOverride : _ctrl.monsterData.aliveHealAmount;
    private int Repeats => (repeatCountOverride != int.MinValue) ? repeatCountOverride : _ctrl.monsterData.aliveHealRepeatCount;

    private void Awake()
    {
        _ctrl = GetComponent<MonsterController>();
    }

    private void OnEnable()
    {
        // MonsterData がない/パラメータ不正なら開始しない
        if (_ctrl?.monsterData == null) return;
        if (Radius <= 0f || Interval <= 0f) return;

        _loop = StartCoroutine(HealLoop());
    }

    private void OnDisable()
    {
        if (_loop != null) { StopCoroutine(_loop); _loop = null; }
    }

    private IEnumerator HealLoop()
    {
        // 他モンスターの Start 完了待ち
        yield return null;

        int repeats = Repeats;
        var wait = new WaitForSeconds(Mathf.Max(0.01f, Interval));

        if (repeats <= 0)
        {
            while (isActiveAndEnabled) { TickHeal(); yield return wait; }
        }
        else
        {
            for (int i = 0; i < repeats && isActiveAndEnabled; i++)
            {
                TickHeal();
                yield return wait;
            }
        }
    }

    private void TickHeal()
    {
        float r = Radius;
        if (r <= 0f) return;

        Vector2 my = new Vector2(transform.position.x, transform.position.z);
        float r2 = r * r;

        var monsters = GameObject.FindGameObjectsWithTag("Monster");
        foreach (var go in monsters)
        {
            if (go == gameObject) continue;

            var otherCtrl = go.GetComponent<MonsterController>();
            var otherHp = go.GetComponentInChildren<MonsterHealth>();
            if (otherCtrl == null || otherCtrl.monsterData == null || otherHp == null) continue;

            Vector2 op = new Vector2(go.transform.position.x, go.transform.position.z);
            if ((op - my).sqrMagnitude > r2) continue;

            int add = Mathf.Max(0, HealAmt);
            if (add <= 0) continue;

            int need = otherHp.MaxHP - otherHp.CurrentHP;
            if (need <= 0) continue;

            otherHp.Heal(Mathf.Min(add, need));
        }
    }
}
