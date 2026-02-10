using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

partial class AdventurerController
{
    // DBから読むプロパティ（DB未設定時は既定値）
    // 内部でしか使わないものは private (デフォルト) のままでOK
    float MonsterOverrideRadius => adventurerData != null ? adventurerData.targetMonsterOverrideRadius : 8f;
    float MonsterHardEngageRadius => adventurerData != null ? adventurerData.targetMonsterHardEngageRadius : 4f;
    float RetargetInterval => adventurerData != null ? adventurerData.targetRetargetInterval : 0.35f;
    float DisengagePadding => adventurerData != null ? adventurerData.targetDisengagePadding : 1f;
    LayerMask MonsterLayer => adventurerData != null ? adventurerData.targetMonsterLayer : 0;

    // 【修正】AttackStateから参照されるため public に変更
    public bool ShowGizmo => adventurerData != null ? adventurerData.gizmoShowAttackRange : true;

    // GizmoFill は Targeting.cs 内でしか使われていないようですが、念のため public にしても問題ありません
    // ここではエラー解消に必要なものに合わせておきます
    Color GizmoFill => adventurerData != null ? adventurerData.gizmoAttackRangeFill : new Color(1f, 0.3f, 0.1f, 0.45f);

    // 【修正】AttackStateから参照されるため public に変更
    public Color GizmoOutline => adventurerData != null ? adventurerData.gizmoAttackRangeOutline : new Color(1f, 0.4f, 0.2f, 0.9f);
    public int GizmoSegments => adventurerData != null ? Mathf.Clamp(adventurerData.gizmoAttackArcSegments, 8, 256) : 64;

    [SerializeField, Tooltip("Core の Transform。未設定ならタグ検索")]
    private Transform coreTarget;

    private float _retargetTimer;
    private Transform _lockedMonster;

    void OnEnable()
    {
        if (coreTarget == null)
        {
            var coreObj = GameObject.FindGameObjectWithTag("Core");
            if (coreObj != null) coreTarget = coreObj.transform;
        }
    }

    private void ReplacePreferredTarget()
    {
        _retargetTimer -= Time.deltaTime;
        if (_retargetTimer > 0f) return;
        _retargetTimer = RetargetInterval;

        Transform next = coreTarget;

        if (_lockedMonster != null)
        {
            float distHard = DistXZ(transform.position, _lockedMonster.position);
            if (distHard <= MonsterHardEngageRadius + DisengagePadding && IsTargetAlive(_lockedMonster))
            {
                target = _lockedMonster;
                return;
            }
            _lockedMonster = null;
        }

        Transform nearestMonster = FindNearestMonsterWithin(MonsterOverrideRadius, out float nearestDist);
        if (nearestMonster != null)
        {
            if (nearestDist <= MonsterHardEngageRadius)
            {
                _lockedMonster = nearestMonster;
                target = _lockedMonster;
                return;
            }
            next = nearestMonster;
        }

        target = next;
    }

    private Transform FindNearestMonsterWithin(float radius, out float nearestDist)
    {
        nearestDist = float.PositiveInfinity;
        Transform best = null;

        // MonsterHealth / TestHealth のいずれかを持つ Transform を候補化
        List<Transform> candidates = new List<Transform>();
        if (MonsterLayer == 0)
        {
            var all = GameObject.FindGameObjectsWithTag("Monster");
            foreach (var go in all)
            {
                Transform ht = GetHealthTransform(go.transform);
                if (ht != null) candidates.Add(ht);
            }
        }
        else
        {
            Collider[] cols = Physics.OverlapSphere(transform.position, radius, MonsterLayer);
            foreach (var c in cols)
            {
                if (c.CompareTag("Monster"))
                {
                    Transform ht = GetHealthTransform(c.transform);
                    if (ht != null) candidates.Add(ht);
                }
            }

            // コライダーが無い・Layer不一致時のフォールバック
            if (candidates.Count == 0)
            {
                var all = GameObject.FindGameObjectsWithTag("Monster");
                foreach (var go in all)
                {
                    Transform ht = GetHealthTransform(go.transform);
                    if (ht != null) candidates.Add(ht);
                }
            }
        }

        float r2 = radius * radius;
        Vector3 selfPos = transform.position;
        foreach (var t in candidates)
        {
            if (!IsTargetAlive(t)) continue;
            Vector3 mp = t.position;
            float d2 = (mp - selfPos).sqrMagnitude;
            if (d2 > r2) continue;
            if (d2 < nearestDist)
            {
                nearestDist = d2;
                best = t;
            }
        }

        if (best != null) nearestDist = Mathf.Sqrt(nearestDist);
        return best;
    }

    // MonsterHealth または TestHealth の Transform を返す
    private Transform GetHealthTransform(Transform root)
    {
        var mh = root.GetComponentInChildren<MonsterHealth>();
        if (mh != null) return mh.transform;

        var th = root.GetComponentInChildren<TestHealth>();
        if (th != null) return th.transform;

        return null;
    }

    // 生存判定を両タイプに対応
    private bool IsTargetAlive(Transform t)
    {
        if (t == null) return false;

        var mh = t.GetComponent<MonsterHealth>();
        if (mh != null) return !mh.IsDead;

        var th = t.GetComponent<TestHealth>();
        if (th != null)
        {
            var dmg = th as IDamageable;
            if (dmg != null)
            {
                try
                {
                    return dmg.GetCurrentHealth() > 0;
                }
                catch
                {
                    return th != null;
                }
            }
            return th != null;
        }

        return false;
    }

    private static float DistXZ(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x;
        float dz = a.z - b.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    // SceneView 用 Gizmo
    private void CallAttackRangeGizmo()
    {
#if UNITY_EDITOR
        if (!ShowGizmo) return;

        float r = currentAttackRange > 0f ? currentAttackRange
                 : adventurerData != null ? adventurerData.attackRange : 0f;
        if (r <= 0f) return;

        Handles.color = GizmoFill;
        Handles.DrawSolidDisc(transform.position, Vector3.up, r);

        float ang = currentAttackAngle > 0f ? currentAttackAngle
                  : adventurerData != null ? adventurerData.attackAngle : 360f;

        if (ang >= 359f)
        {
            Handles.color = GizmoOutline;
            Handles.DrawWireDisc(transform.position, Vector3.up, r);
        }
        else
        {
            Vector3 fwd = transform.right;
            Quaternion baseRot = Quaternion.LookRotation(fwd, Vector3.up);

            int segs = GizmoSegments;
            float half = ang * 0.5f;
            float start = -half;
            float step = ang / segs;

            List<Vector3> arcPoints = new List<Vector3>(segs + 2) { transform.position };
            for (int i = 0; i <= segs; i++)
            {
                float a = start + step * i;
                Quaternion rot = Quaternion.AngleAxis(a, Vector3.up) * baseRot;
                Vector3 dir = rot * Vector3.forward;
                arcPoints.Add(transform.position + dir.normalized * r);
            }

            Handles.color = GizmoOutline;
            Handles.DrawAAPolyLine(3f, arcPoints.ToArray());
            Handles.color = GizmoFill;
            Handles.DrawAAConvexPolygon(arcPoints.ToArray());
        }
#endif
    }
}