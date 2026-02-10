using System;
using UnityEngine;
using System.Collections.Generic;

public class MonsterAttackState : MonsterBaseState
{
    private MonsterData cachedData;
    private Action<MonsterController> attackImpl;
    private enum FlurryPhase { None, Approach, Flurry, Cooldown }
    private FlurryPhase flurryPhase = FlurryPhase.None;
    private int currentComboHits = 0;
    private float flurryTimer = 0f;
    private float cooldownTimer = 0f;
    private bool initialized = false;

    private bool IsRanged(MonsterController m) => m.UseRangedEffects || m.Muzzle != null;

    public override void Execute(MonsterController monster)
    {
        if (!initialized)
        {
            cachedData = monster.monsterData;
            flurryPhase = FlurryPhase.None;
            currentComboHits = 0;
            flurryTimer = 0f;
            cooldownTimer = 0f;
            initialized = true;
        }

        if (monster == null) return;
        if (monster.target == null)
        {
            if (monster.agent != null && monster.agent.enabled)
            {
                monster.agent.isStopped = false;
                monster.agent.ResetPath();
            }
            return;
        }

        if (attackImpl == null)
        {
            string nameKey = cachedData.monsterName ?? "Base";
            nameKey = nameKey.Trim();

            switch (nameKey)
            {
                case "HP":
                    attackImpl = (m) =>
                    {
                        float distance2D = Mathf.Sqrt(MonsterController.Dist2(m.Pos2(), m.TargetPos2()));
                        float enterRange = Mathf.Sqrt(cachedData.attackRange);
                        float leaveRange = enterRange * 1.25f;
                        float hitInterval = Mathf.Max(0.05f, cachedData.attackCooldown * 0.33f);
                        int maxHits = Mathf.Max(1, cachedData.attackCount);

                        switch (flurryPhase)
                        {
                            case FlurryPhase.None:
                                flurryPhase = FlurryPhase.Approach;
                                currentComboHits = 0;
                                break;

                            case FlurryPhase.Approach:
                                if (distance2D > enterRange)
                                {
                                    Vector3 dir = (m.target.position - m.transform.position);
                                    dir.y = 0f;
                                    dir = dir.sqrMagnitude > 1e-6f ? dir.normalized : Vector3.zero;
                                    MoveTowardsXZ(m, dir, cachedData.moveSpeed);
                                }
                                else
                                {
                                    StopAgentIfAny(m);
                                    flurryPhase = FlurryPhase.Flurry;
                                    flurryTimer = 0f;
                                    currentComboHits = 0;
                                    // 接近完了時に自分側のエフェクトを一度再生
                                    PlaySelfAttackEffect(m);
                                }
                                break;

                            case FlurryPhase.Flurry:
                                if (distance2D > leaveRange)
                                {
                                    flurryPhase = FlurryPhase.Approach;
                                    break;
                                }

                                flurryTimer += Time.deltaTime;
                                if (flurryTimer >= hitInterval)
                                {
                                    flurryTimer = 0f;
                                    currentComboHits++;
                                    PlaneAttack(m, m.CurrentAttackPower);
                                    if (currentComboHits >= maxHits)
                                    {
                                        flurryPhase = FlurryPhase.Cooldown;
                                        cooldownTimer = cachedData.attackCooldown;
                                    }
                                }
                                break;

                            case FlurryPhase.Cooldown:
                                cooldownTimer -= Time.deltaTime;
                                if (cooldownTimer <= 0f)
                                {
                                    flurryPhase = FlurryPhase.None;
                                }
                                break;
                        }
                    };
                    break;

                default:
                    attackImpl = (m) =>
                    {
                        float distance2D = Mathf.Sqrt(MonsterController.Dist2(m.Pos2(), m.TargetPos2()));
                        float enterRange = Mathf.Sqrt(cachedData.attackRange);

                        if (distance2D <= enterRange)
                        {
                            StopAgentIfAny(m);

                            cooldownTimer -= Time.deltaTime;
                            if (cooldownTimer <= 0f)
                            {
                                var sink = FindDamageSink(m.target);
                                if (sink.IsValid)
                                {
                                    sink.Apply(m.CurrentAttackPower);
                                    // 対象側演出
                                    PlayTargetAttackEffect(m, m.target);
                                }
                                // 自分側演出
                                PlaySelfAttackEffect(m);

                                cooldownTimer = Mathf.Max(0.05f, cachedData.attackCooldown);
                            }
                        }
                        else
                        {
                            Vector3 dir = (m.target.position - m.transform.position);
                            dir.y = 0f;
                            dir = dir.sqrMagnitude > 1e-6f ? dir.normalized : Vector3.zero;
                            MoveTowardsXZ(m, dir, cachedData.moveSpeed);
                        }
                    };
                    break;
            }
        }

        attackImpl(monster);
    }

    private static void StopAgentIfAny(MonsterController m)
    {
        if (m.agent != null && m.agent.enabled)
        {
            m.agent.isStopped = true;
            m.agent.ResetPath();
        }
    }

    private static void MoveTowardsXZ(MonsterController m, Vector3 dirXZ, float speed)
    {
        if (m.agent != null && m.agent.enabled)
        {
            m.agent.isStopped = false;
            m.agent.SetDestination(m.target.position);
        }
        else
        {
            if (dirXZ.sqrMagnitude > 1e-6f)
            {
                m.transform.position += dirXZ * speed * Time.deltaTime;
            }
        }
    }

    private struct DamageSink
    {
        public Action<int> Apply;
        public bool IsValid => Apply != null;
    }

    private static DamageSink FindDamageSink(Transform t)
    {
        if (t == null) return default;
        var d = t.GetComponentInParent<IDamageable>();
        if (d == null) d = t.GetComponent<IDamageable>();
        if (d == null) d = t.GetComponentInChildren<IDamageable>();
        if (d != null) return new DamageSink { Apply = (amt) => d.TakeDamage(amt) };

        var ah = t.GetComponentInParent<AdventurerHealth>();
        if (ah == null) ah = t.GetComponent<AdventurerHealth>();
        if (ah == null) ah = t.GetComponentInChildren<AdventurerHealth>();
        if (ah != null) return new DamageSink { Apply = (amt) => ah.TakeDamage(amt) };

        var mh = t.GetComponentInParent<MonsterHealth>();
        if (mh == null) mh = t.GetComponent<MonsterHealth>();
        if (mh == null) mh = t.GetComponentInChildren<MonsterHealth>();
        if (mh != null) return new DamageSink { Apply = (amt) => mh.TakeDamage(amt) };

        return default;
    }

    public void PlaneAttack(MonsterController monster, int damage)
    {
        if (monster == null || cachedData == null) return;

        // 発射時：自分側演出（火の玉など）
        PlaySelfAttackEffect(monster);

        // 進行方向（XZ）
        Vector3 fwd = monster.transform.forward;
        if (monster.target != null)
        {
            Vector3 dir = monster.target.position - monster.transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 1e-6f) fwd = dir.normalized;
        }
        fwd = new Vector3(fwd.x, 0f, fwd.z).normalized;
        if (fwd.sqrMagnitude < 1e-6f) fwd = monster.transform.forward;

        // スポーン位置（見た目は OnAttackShoot の SimpleProjectile が担当）
        Vector3 ofs = cachedData.planeLocalSpawnOffset;
        Vector3 spawnPos = monster.transform.TransformPoint(ofs);

        // 可視Quadの強制生成は廃止。非表示の数式判定用オブジェクトのみ生成。
        var go = new GameObject("_MathPlaneProjectile");
        go.transform.SetPositionAndRotation(spawnPos, Quaternion.identity);
        // レンダラー・コライダーは付けない（見えない・当たらない）

        var proj = go.AddComponent<_MathPlaneProjectile>();
        proj.Init(new _MathPlaneProjectile.Params
        {
            owner = monster,
            forward = fwd,
            damage = damage,
            speed = Mathf.Max(0.01f, cachedData.planeSpeed),
            maxLifetime = Mathf.Max(0f, cachedData.planeMaxLifetime),
            length = Mathf.Max(0.01f, cachedData.planeLength),
            thickness = Mathf.Max(0.01f, cachedData.planeThickness),
            defaultTargetRadius = Mathf.Max(0f, cachedData.planeTargetHitRadiusDefault),
            hitOncePerTarget = cachedData.planeHitOncePerTarget,
            attackRangeSqr = Mathf.Max(0f, cachedData.attackRange),
            debugLog = cachedData.planeDebugLog,
            effectDef = monster.RangedEffect,
            muzzle = monster.Muzzle
        });
    }

    private class _MathPlaneProjectile : MonoBehaviour
    {
        public struct Params
        {
            public MonsterController owner;
            public Vector3 forward;
            public int damage;
            public float speed;
            public float maxLifetime;
            public float length;
            public float thickness;
            public float defaultTargetRadius;
            public bool hitOncePerTarget;
            public float attackRangeSqr;
            public bool debugLog;
            public AttackEffectDefinition effectDef;
            public Transform muzzle;
        }

        private Params p;
        private float age;
        private Vector2 prevPos2;
        private HashSet<int> alreadyHit = new HashSet<int>();

        static Vector2 XZ(Vector3 v) => new Vector2(v.x, v.z);
        static float DistSqr(Vector2 a, Vector2 b) { var d = a - b; return d.x * d.x + d.y * d.y; }

        public void Init(Params prm)
        {
            p = prm;
            p.forward.y = 0f;
            p.forward = p.forward.sqrMagnitude > 1e-6f ? p.forward.normalized : Vector3.forward;
            // 非表示だが、内部パラメータとして厚み・長さを保持
            prevPos2 = XZ(transform.position);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            Vector3 cur3 = transform.position;
            Vector3 next3 = cur3 + p.forward * (p.speed * dt);

            Vector2 C = XZ(p.owner.transform.position);
            float R2 = p.attackRangeSqr;
            float R = Mathf.Sqrt(R2);
            Vector2 A = prevPos2;
            Vector2 B = XZ(next3);
            if (SegmentCrossCircle(A, B, C, R, out float tHit))
            {
                Vector2 Pcap = Vector2.Lerp(A, B, tHit);
                Vector3 cap3 = new Vector3(Pcap.x, next3.y, Pcap.y);
                transform.position = cap3 - p.forward * 0.01f;
                Destroy(gameObject);
                return;
            }

            transform.position = next3;

            var tgt = p.owner.target;
            if (tgt != null)
            {
                int id = tgt.GetInstanceID();
                if (!p.hitOncePerTarget || !alreadyHit.Contains(id))
                {
                    Vector2 T = XZ(tgt.position);
                    float rt = Mathf.Max(0f, p.defaultTargetRadius);
                    Vector2 f2 = new Vector2(p.forward.x, p.forward.z).normalized;
                    float halfL = p.length * 0.5f;
                    float rw = p.thickness * 0.5f;
                    float rc = rt + rw;

                    bool hit =
                        SegmentCircleHit(A, B, T, rc) ||
                        SegmentCircleHit(A + f2 * halfL, B + f2 * halfL, T, rc) ||
                        SegmentCircleHit(A - f2 * halfL, B - f2 * halfL, T, rc);

                    if (hit)
                    {
                        var sink = FindDamageSink(tgt);
                        if (sink.IsValid) sink.Apply(p.damage);
                        alreadyHit.Add(id);

                        if (p.effectDef != null)
                        {
                            var ctx = new AttackEffectContext
                            {
                                attacker = p.owner.transform,
                                target = tgt,
                                kind = AttackVisualKind.Ranged,
                                attackerMuzzle = p.muzzle
                            };
                            EffectPlaybackService.Instance.PlayAttackEffect(p.effectDef, ctx);
                        }

                        Destroy(gameObject);
                        return;
                    }
                }
            }

            age += dt;
            if (p.maxLifetime > 0f && age >= p.maxLifetime)
            {
                Destroy(gameObject);
                return;
            }

            prevPos2 = XZ(transform.position);
        }

        static bool SegmentCrossCircle(Vector2 A, Vector2 B, Vector2 C, float r, out float t)
        {
            Vector2 d = B - A;
            Vector2 f = A - C;
            float a = Vector2.Dot(d, d);
            float b = 2f * Vector2.Dot(f, d);
            float c = Vector2.Dot(f, f) - r * r;
            float disc = b * b - 4f * a * c;
            t = 0f;
            if (disc < 0f || a <= 1e-12f) return false;
            float s = Mathf.Sqrt(disc);
            float t1 = (-b - s) / (2f * a);
            float t2 = (-b + s) / (2f * a);
            bool ok1 = t1 >= 0f && t1 <= 1f;
            bool ok2 = t2 >= 0f && t2 <= 1f;
            if (!ok1 && !ok2) return false;
            t = ok1 && ok2 ? Mathf.Min(t1, t2) : (ok1 ? t1 : ok2 ? t2 : 0f);
            return true;
        }

        static bool SegmentCircleHit(Vector2 A, Vector2 B, Vector2 center, float r)
        {
            Vector2 AB = B - A;
            float len2 = Vector2.Dot(AB, AB);
            if (len2 <= 1e-12f) return DistSqr(center, A) <= r * r;
            float u = Mathf.Clamp01(Vector2.Dot(center - A, AB) / len2);
            Vector2 Q = A + AB * u;
            return DistSqr(center, Q) <= r * r;
        }
    }

    // ここから追加：演出ヘルパ（自分側／対象側）
    private void PlaySelfAttackEffect(MonsterController m)
    {
        var def = IsRanged(m) ? m.RangedEffect : m.MeleeEffect;
        if (def != null)
        {
            var ctx = new AttackEffectContext {
                attacker = m.transform, target = null,
                kind = IsRanged(m) ? AttackVisualKind.Ranged : AttackVisualKind.Melee,
                attackerMuzzle = m.Muzzle
            };
            EffectPlaybackService.Instance.PlayAttackEffect(def, ctx);
        }

        // 追加：アニメーション（自分側）
        var anim = m.Animator;
        if (anim != null)
        {
            string trig = IsRanged(m) ? m.RangedTriggerName : m.MeleeTriggerName;
            if (!string.IsNullOrEmpty(trig)) anim.SetTrigger(trig);
        }
    }

    private void PlayTargetAttackEffect(MonsterController m, Transform target)
    {
        var def = IsRanged(m) ? m.RangedEffect : m.MeleeEffect;
        if (def != null && target != null)
        {
            var ctx = new AttackEffectContext {
                attacker = m.transform, target = target,
                kind = IsRanged(m) ? AttackVisualKind.Ranged : AttackVisualKind.Melee,
                attackerMuzzle = m.Muzzle
            };
            EffectPlaybackService.Instance.PlayAttackEffect(def, ctx);
        }
    }
}
