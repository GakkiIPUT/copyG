using UnityEngine;
using System.Collections;

public class MonsterDamageDebug : MonoBehaviour
{
    [Header("ダメージ設定")]
    public int damage = 10;
    public bool onceOnStart = true;
    public float startDelay = 0.25f;

    public bool repeat = false;
    public float repeatInterval = 1.0f;

    [Header("任意トリガー")]
    public KeyCode hotkey = KeyCode.H; // H を押すとダメージ

    private void Start()
    {
        if (onceOnStart) StartCoroutine(DamageAfterDelay());
        if (repeat) StartCoroutine(RepeatDamage());
    }

    private IEnumerator DamageAfterDelay()
    {
        yield return new WaitForSeconds(startDelay);
        DamageAll();
    }

    private IEnumerator RepeatDamage()
    {
        var wait = new WaitForSeconds(Mathf.Max(0.05f, repeatInterval));
        while (true)
        {
            DamageAll();
            yield return wait;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(hotkey)) DamageAll();
    }

    public void DamageAll()
    {
        var monsters = GameObject.FindGameObjectsWithTag("Monster");
        foreach (var go in monsters)
        {
            var mh = go.GetComponentInChildren<MonsterHealth>(); // 子にあっても拾える
            if (mh == null) continue;

            int before = mh.CurrentHP;
            mh.TakeDamage(Mathf.Max(1, damage));
            Debug.Log($"[DebugDamage] {go.name} に {damage} ダメージ: {before} → {mh.CurrentHP}");
        }
    }
}
