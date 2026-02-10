using UnityEngine;

[DisallowMultipleComponent]
public class MonsterDeathEffect : MonoBehaviour
{
    [SerializeField] private bool debugDeathEffect = true;
    private bool _emitted = false;

    /// <summary>
    /// モンスター死亡時に1度だけ呼ばれる総合エントリ。
    /// MonsterData.deathEffectType に応じて個別効果を発動します。
    /// </summary>
    public void EmitDeathEffect(MonsterController self)
    {
        if (_emitted || self == null || self.monsterData == null) return;
        _emitted = true;

        var data = self.monsterData;
        switch (data.deathEffectType)
        {
            case DeathEffectType.None: return;
            case DeathEffectType.Explosion: EmitExplosionDamage(self); break;
            case DeathEffectType.HealAllies: EmitHealAllies(self); break;
            case DeathEffectType.BuffAlliesAttack: EmitBuffAlliesAttack(self); break;
            case DeathEffectType.BuffAlliesSpeed: EmitBuffAlliesSpeed(self); break;
            case DeathEffectType.SlowEnemies: EmitSlowEnemies(self); break;
            case DeathEffectType.PoisonSwamp: SpawnPoisonSwamp(self); break;
            case DeathEffectType.PermanentBuffLegacy: EmitPermanentBuff(self); break;
        }
    }

    /// <summary>
    /// 互換用：既存恒久バフ（deathSpeed/deathAttack）を周囲味方へ配布。
    /// EmitDeathEffect 側で多重発火を防いでいるため、ここでは _emitted 判定しません。
    /// </summary>
    private void EmitPermanentBuff(MonsterController self)
    {
        var data = self.monsterData;
        float radius = Mathf.Max(0f, data.deathEffectCircle);
        if (radius <= 0f) return;

        float addSpeed = Mathf.Max(0f, data.deathSpeed);
        int addAtk = Mathf.Max(0, Mathf.RoundToInt(data.deathAttack));

        Vector2 center = new Vector2(transform.position.x, transform.position.z);
        float r2 = radius * radius;
        int sourceId = gameObject.GetInstanceID();

        int applied = 0;

        if (debugDeathEffect)
        {
            Debug.Log($"[DeathEffect/Legacy] source={self.name}(ID:{sourceId}) radius={radius:F2} add(SPD:{addSpeed}, ATK:{addAtk})");
        }

        var all = GameObject.FindGameObjectsWithTag("Monster");
        foreach (var go in all)
        {
            if (go == self.gameObject) continue;

            var otherCtrl = go.GetComponent<MonsterController>();
            var otherHp = go.GetComponentInChildren<MonsterHealth>();
            if (otherCtrl == null || otherHp == null || otherHp.IsDead) continue;

            Vector2 op = new Vector2(go.transform.position.x, go.transform.position.z);
            float dist2 = (op - center).sqrMagnitude;
            if (dist2 > r2) continue;

            otherCtrl.AddPermanentDeathBuff(sourceId, addSpeed, addAtk);

            if (debugDeathEffect)
            {
                float dist = Mathf.Sqrt(dist2);
                Debug.Log($"[DeathEffect/Legacy->Apply] {self.name}(ID:{sourceId}) -> {otherCtrl.name} dist={dist:F2}m (+SPD {addSpeed}, +ATK {addAtk})");
            }
            applied++;
        }

        if (debugDeathEffect)
        {
            Debug.Log($"[DeathEffect/LegacySummary] {self.name} applied to {applied} targets.");
        }
    }

    /// <summary>死亡地点中心に、敵（Adventurer）へ範囲ダメージ。</summary>
    private void EmitExplosionDamage(MonsterController self)
    {
        var data = self.monsterData;
        float radius = Mathf.Max(0f, data.deathEffectCircle);
        int dmg = Mathf.Max(0, data.deathExplosionDamage);
        if (radius <= 0f || dmg <= 0) return;

        Vector2 center = new Vector2(transform.position.x, transform.position.z);
        float r2 = radius * radius;
        int hits = 0;

        var advs = AdventurerRegistry.All;
        for (int i = 0; i < advs.Count; i++)
        {
            var a = advs[i];
            if (a == null) continue;
            var hp = a.GetComponent<AdventurerHealth>();
            if (hp == null || hp.IsDead) continue;

            Vector2 pos = new Vector2(a.transform.position.x, a.transform.position.z);
            if ((pos - center).sqrMagnitude > r2) continue;

            hp.TakeDamage(dmg);
            hits++;
        }

        if (debugDeathEffect)
            Debug.Log($"[DeathEffect/Explosion-NoCollider] hits={hits}, radius={radius:F2}, dmg={dmg}");
    }

    /// <summary>死亡地点中心に、周囲の味方モンスターを単発回復。</summary>
    private void EmitHealAllies(MonsterController self)
    {
        var data = self.monsterData;
        float radius = Mathf.Max(0f, data.deathEffectCircle);
        int heal = Mathf.Max(0, data.deathHealAmount);
        if (radius <= 0f || heal <= 0) return;

        Vector2 center = new Vector2(transform.position.x, transform.position.z);
        float r2 = radius * radius;

        var all = GameObject.FindGameObjectsWithTag("Monster");
        foreach (var go in all)
        {
            if (go == self.gameObject) continue;
            var otherCtrl = go.GetComponent<MonsterController>();
            var otherHp = go.GetComponentInChildren<MonsterHealth>();
            if (otherCtrl == null || otherHp == null || otherHp.IsDead) continue;

            Vector2 op = new Vector2(go.transform.position.x, go.transform.position.z);
            if ((op - center).sqrMagnitude > r2) continue;

            otherHp.Heal(heal);
        }
    }

    /// <summary>周囲味方に攻撃力バフを付与（時間制 or 恒久）。</summary>
    private void EmitBuffAlliesAttack(MonsterController self)
    {
        var data = self.monsterData;
        float radius = Mathf.Max(0f, data.deathEffectCircle);
        int addAtk = Mathf.Max(0, Mathf.RoundToInt(data.deathAttack));
        if (radius <= 0f || addAtk <= 0) return;

        float duration = data.deathBuffAttackDuration;
        Vector2 center = new Vector2(transform.position.x, transform.position.z);
        float r2 = radius * radius;
        int sourceId = gameObject.GetInstanceID();

        var all = GameObject.FindGameObjectsWithTag("Monster");
        foreach (var go in all)
        {
            if (go == self.gameObject) continue;
            var otherCtrl = go.GetComponent<MonsterController>();
            var otherHp = go.GetComponentInChildren<MonsterHealth>();
            if (otherCtrl == null || otherHp == null || otherHp.IsDead) continue;

            Vector2 op = new Vector2(go.transform.position.x, go.transform.position.z);
            if ((op - center).sqrMagnitude > r2) continue;

            if (duration <= 0f)
            {
                otherCtrl.AddPermanentDeathBuff(sourceId, 0f, addAtk);
            }
            else
            {
                otherCtrl.AddTimedAttackBuff(addAtk, duration);
            }
        }
    }

    /// <summary>周囲味方に移動速度バフを付与（時間制 or 恒久）。</summary>
    private void EmitBuffAlliesSpeed(MonsterController self)
    {
        var data = self.monsterData;
        float radius = Mathf.Max(0f, data.deathEffectCircle);
        float addSpeed = Mathf.Max(0f, data.deathSpeed);
        if (radius <= 0f || addSpeed <= 0f) return;

        float duration = data.deathBuffSpeedDuration;
        Vector2 center = new Vector2(transform.position.x, transform.position.z);
        float r2 = radius * radius;
        int sourceId = gameObject.GetInstanceID();

        var all = GameObject.FindGameObjectsWithTag("Monster");
        foreach (var go in all)
        {
            if (go == self.gameObject) continue;
            var otherCtrl = go.GetComponent<MonsterController>();
            var otherHp = go.GetComponentInChildren<MonsterHealth>();
            if (otherCtrl == null || otherHp == null || otherHp.IsDead) continue;

            Vector2 op = new Vector2(go.transform.position.x, go.transform.position.z);
            if ((op - center).sqrMagnitude > r2) continue;

            if (duration <= 0f)
            {
                otherCtrl.AddPermanentDeathBuff(sourceId, addSpeed, 0);
            }
            else
            {
                otherCtrl.AddTimedSpeedBuff(addSpeed, duration);
            }
        }
    }

    /// <summary>死亡地点中心に、敵（Adventurer）へスローを付与。</summary>
    private void EmitSlowEnemies(MonsterController self)
    {
        var data = self.monsterData;
        float radius = Mathf.Max(0f, data.deathEffectCircle);
        float mult = Mathf.Clamp(data.deathSlowMultiplier, 0f, 1f);
        float duration = data.deathSlowDuration;
        if (radius <= 0f || mult >= 1f) return;

        // 見た目：水たまりをモンスターの死亡位置に生成（X+90度回転のみ）
        if (data.deathSlowPuddlePrefab != null)
        {
            Vector3 spawnPos = self.transform.position;           // ← self を使用
            Quaternion spawnRot = Quaternion.Euler(90f, 0f, 0f);
            var puddleObj = GameObject.Instantiate(data.deathSlowPuddlePrefab, spawnPos, spawnRot);
            Debug.Log($"[SlowPuddle] spawn at {spawnPos}");

            var puddle = puddleObj.GetComponent<SlowPuddle>();
            if (puddle != null)
            {
                puddle.slowMultiplier = (data.deathSlowPuddleMultiplier > 0f) ? data.deathSlowPuddleMultiplier : mult;
                puddle.debuffDuration = (data.deathSlowPuddleDebuffDuration != 0f) ? data.deathSlowPuddleDebuffDuration : duration;
                puddle.lifeTime = data.deathSlowPuddleDuration;
            }
        }

        // 即時スロー付与は従来どおり（中心も self.transform.position を基準に）
        Vector2 center = new Vector2(self.transform.position.x, self.transform.position.z);
        float r2 = radius * radius;
        int slowed = 0;
        var advs = AdventurerRegistry.All;
        for (int i = 0; i < advs.Count; i++)
        {
            var a = advs[i];
            if (a == null) continue;
            var hp = a.GetComponent<AdventurerHealth>();
            if (hp == null || hp.IsDead) continue;

            Vector2 pos = new Vector2(a.transform.position.x, a.transform.position.z);
            if ((pos - center).sqrMagnitude > r2) continue;

            a.ApplyMoveSpeedDebuff(mult, duration);
            slowed++;
        }

        if (debugDeathEffect)
            Debug.Log($"[DeathEffect/Slow-NoCollider] slowed={slowed}, mult={mult:F2}, dur={(duration>0f?duration.ToString("F2"):"perm")}");
    }

    /// <summary>死亡地点に毒沼プレハブを生成し、パラメータを設定。</summary>
    private void SpawnPoisonSwamp(MonsterController self)
    {
        var data = self.monsterData;
        if (data.deathPoisonSwampPrefab == null) return;

        Vector3 spawnPos = self.transform.position;               // ← self を使用
        Quaternion spawnRot = Quaternion.Euler(90f, 0f, 0f);
        GameObject swampObj = GameObject.Instantiate(data.deathPoisonSwampPrefab, spawnPos, spawnRot);
        Debug.Log($"[PoisonSwamp] spawn at {spawnPos}");

        var swamp = swampObj.GetComponent<PoisonSwamp>();
        if (swamp != null)
        {
            swamp.lifeTime = data.deathPoisonSwampDuration;
            swamp.damagePerTick = data.deathPoisonDamagePerTick;
            swamp.tickInterval = data.deathPoisonTickInterval;
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        var ctrl = GetComponent<MonsterController>();
        var data = ctrl != null ? ctrl.monsterData : null;
        if (data == null || data.deathEffectCircle <= 0f) return;

        Gizmos.color = new Color(1f, 0.6f, 0f, 0.9f);
        Gizmos.DrawWireSphere(transform.position, data.deathEffectCircle);
    }
#endif
}
