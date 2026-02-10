using UnityEngine;
using Effects;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class AdventurerAttackState : AdventurerBaseState
{
    private float attackCooldownTimer = 0f;

    private int multiAttackDone = 0;
    private float multiAttackTimer = 0f;
    private bool isInMultiSequence = false;

    private bool IsRanged(AdventurerController a) => (a.RangedEffect != null) || (a.Muzzle != null);

    private void ShootProjectile(AdventurerController a, Transform target)
    {
        var def = a.RangedEffect;
        if (!IsRanged(a) || def == null || target == null) return;

        Vector3 startPos = (a.Muzzle != null) ? a.Muzzle.position : a.transform.position;
        Vector3 targetXZ = new Vector3(target.position.x, startPos.y, target.position.z);
        float desiredDuration = 0.5f;
        float dist = Vector3.Distance(startPos, targetXZ);
        float speed = (dist > 1e-6f) ? (dist / Mathf.Max(0.01f, desiredDuration)) : 8f;
        float maxLife = Mathf.Max(desiredDuration + 0.1f, 1.5f);
        float arc = 0f;

        System.Action onArrived = () =>
        {
            PlayTargetAttackEffect(a, target);
        };

        SimpleProjectile.Spawn(
            def.selfEffectPrefab,
            startPos,
            target,
            speed,
            maxLife,
            arc,
            onArrived
        );
    }

    public override void Execute(AdventurerController adventurer)
    {
        if (adventurer.target == null || adventurer.adventurerData == null)
            return;

        if (!adventurer.adventurerData.canMoveWhileAttacking && adventurer.agent != null)
        {
            adventurer.agent.SetDestination(adventurer.transform.position);
        }

        Vector3 dir = (adventurer.target.position - adventurer.transform.position).normalized;
        dir.y = 0;
        if (dir != Vector3.zero)
        {
            adventurer.virtualForward = Vector3.Slerp(adventurer.virtualForward, dir, 10f * Time.deltaTime).normalized;
        }

        if (adventurer.adventurerData.attackType == AttackType.Healer)
        {
            HandleSingleHeal(adventurer);
        }
        else if (adventurer.adventurerData.attackType == AttackType.AreaHealer)
        {
            HandleAreaHeal(adventurer);
        }
        else
        {
            switch (adventurer.adventurerData.attackType)
            {
                case AttackType.Single:
                case AttackType.Area:
                case AttackType.Split:
                    HandleNormalAttack(adventurer);
                    break;
                case AttackType.Multi:
                    HandleMultiAttack(adventurer);
                    break;
            }
        }

        if (Application.isPlaying && adventurer.ShowGizmo)
        {
            DrawAttackAreaRuntime(adventurer);
        }
    }

    private void HandleSingleHeal(AdventurerController adventurer)
    {
        attackCooldownTimer += Time.deltaTime;
        if (attackCooldownTimer >= adventurer.currentAttackCooldown)
        {
            PerformSingleHeal(adventurer);
            attackCooldownTimer = 0f;
        }
    }

    private void PerformSingleHeal(AdventurerController adventurer)
    {
        Transform ally = FindSingleHealTarget(adventurer);
        if (ally == null) return;

        AdventurerHealth hp = ally.GetComponent<AdventurerHealth>();
        if (hp == null) return;

        int healAmount = adventurer.currentAttackPower;
        Debug.Log($"[Single Heal] {adventurer.adventurerName} → {hp.adventurerName} を {healAmount} 回復");
        hp.Heal(healAmount);
    }

    private Transform FindSingleHealTarget(AdventurerController adventurer)
    {
        List<Transform> allies = new List<Transform>();
        foreach (string tag in adventurer.adventurerData.targetTags)
        {
            GameObject[] list = GameObject.FindGameObjectsWithTag(tag);
            foreach (var obj in list) allies.Add(obj.transform);
        }
        if (allies.Count == 0) return null;

        if (adventurer.adventurerData.targetMode == TargetSelectMode.Nearest)
        {
            Transform nearest = null;
            float bestDist = Mathf.Infinity;
            foreach (Transform t in allies)
            {
                float dist = Vector3.Distance(adventurer.transform.position, t.position);
                if (dist < bestDist) { bestDist = dist; nearest = t; }
            }
            return nearest;
        }

        if (adventurer.adventurerData.targetMode == TargetSelectMode.LowestHP)
        {
            Transform weakest = null;
            float lowestRatio = 999f;
            foreach (Transform t in allies)
            {
                AdventurerHealth hp = t.GetComponent<AdventurerHealth>();
                if (hp == null) continue;
                float ratio = hp.GetHPPercent();
                if (ratio < lowestRatio) { lowestRatio = ratio; weakest = t; }
            }
            return weakest;
        }
        return null;
    }

    private void HandleAreaHeal(AdventurerController adventurer)
    {
        attackCooldownTimer += Time.deltaTime;
        if (attackCooldownTimer >= adventurer.currentAttackCooldown)
        {
            PerformAreaHeal(adventurer);
            attackCooldownTimer = 0f;
        }
    }

    private void PerformAreaHeal(AdventurerController adventurer)
    {
        List<Transform> allies = FindTargetsInArea(adventurer);
        if (allies.Count == 0) return;

        int healAmount = adventurer.currentAttackPower;
        foreach (Transform ally in allies)
        {
            AdventurerHealth hp = ally.GetComponent<AdventurerHealth>();
            if (hp != null)
            {
                Debug.Log($"[Area Heal] {adventurer.adventurerName} → {hp.adventurerName} を {healAmount} 回復");
                hp.Heal(healAmount);
            }
        }
    }

    private void HandleNormalAttack(AdventurerController adventurer)
    {
        attackCooldownTimer += Time.deltaTime;
        if (attackCooldownTimer >= adventurer.currentAttackCooldown)
        {
            if (adventurer.adventurerData.attackType == AttackType.Single)
                PerformSingleAttack(adventurer);
            else if (adventurer.adventurerData.attackType == AttackType.Area)
                PerformAreaAttack(adventurer);
            else if (adventurer.adventurerData.attackType == AttackType.Split)
                PerformSplitAttack(adventurer);

            attackCooldownTimer = 0f;
        }
    }

    private void HandleMultiAttack(AdventurerController adventurer)
    {
        if (!isInMultiSequence)
        {
            if (attackCooldownTimer >= adventurer.currentAttackCooldown)
            {
                isInMultiSequence = true;
                multiAttackDone = 0;
                multiAttackTimer = 0f;
                attackCooldownTimer = 0f;
                PlaySelfAttackEffect(adventurer);
            }
            else
            {
                attackCooldownTimer += Time.deltaTime;
            }
        }
        else
        {
            multiAttackTimer += Time.deltaTime;
            float interval = adventurer.adventurerData.multiAttackDuration /
                             adventurer.adventurerData.multiAttackCount;

            if (multiAttackDone < adventurer.adventurerData.multiAttackCount &&
                multiAttackTimer >= interval * multiAttackDone)
            {
                if (adventurer.adventurerData.multiAttackMode == MultiAttackMode.SingleBase)
                    PerformSingleAttack(adventurer);
                else
                    PerformAreaAttack(adventurer);

                multiAttackDone++;
            }

            if (multiAttackTimer >= adventurer.adventurerData.multiAttackDuration)
            {
                isInMultiSequence = false;
                attackCooldownTimer = 0f;
            }
        }
    }

    private void PerformSingleAttack(AdventurerController adventurer)
    {
        Debug.Log($"[Attack] {adventurer.adventurerName} が単体攻撃！");
        Transform target = adventurer.target;
        PlaySelfAttackEffect(adventurer);
        if (target != null)
        {
            IDamageable damageable = target.GetComponent<IDamageable>();
            damageable?.TakeDamage(adventurer.currentAttackPower);
            PlayAttackEffects(adventurer, target);

            // 遠距離見た目の弾も撃つ（必要な場合）
            ShootProjectile(adventurer, target);
        }
        else
        {
            PlaySelfAttackEffect(adventurer);
        }
    }

    private void PerformAreaAttack(AdventurerController adventurer)
    {
        Debug.Log($"[Attack] {adventurer.adventurerName} が範囲攻撃！");
        List<Transform> targets = FindTargetsInArea(adventurer);
        PlaySelfAttackEffect(adventurer);
        foreach (Transform t in targets)
        {
            IDamageable damageable = t.GetComponent<IDamageable>();
            damageable?.TakeDamage(adventurer.currentAttackPower);
            PlayTargetAttackEffect(adventurer, t);
        }
    }

    private void PerformSplitAttack(AdventurerController adventurer)
    {
        Debug.Log($"[Attack] {adventurer.adventurerName} が分配攻撃！");
        List<Transform> targets = FindTargetsInArea(adventurer);
        if (targets.Count == 0) { PlaySelfAttackEffect(adventurer); return; }

        int splitDamage = Mathf.Max(1, adventurer.currentAttackPower / targets.Count);
        PlaySelfAttackEffect(adventurer);
        foreach (Transform t in targets)
        {
            IDamageable damageable = t.GetComponent<IDamageable>();
            damageable?.TakeDamage(splitDamage);
            PlayTargetAttackEffect(adventurer, t);
        }
    }

    private List<Transform> FindTargetsInArea(AdventurerController adventurer)
    {
        List<Transform> targets = new List<Transform>();
        foreach (string tag in adventurer.adventurerData.targetTags)
        {
            GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);
            foreach (GameObject obj in objs)
            {
                Vector3 dirToTarget = (obj.transform.position - adventurer.transform.position).normalized;
                dirToTarget.y = 0;
                float dist = Vector3.Distance(adventurer.transform.position, obj.transform.position);
                if (dist <= adventurer.currentAttackRange)
                {
                    float angle = Vector3.Angle(adventurer.virtualForward, dirToTarget);
                    if (angle <= adventurer.currentAttackAngle / 2f)
                    {
                        targets.Add(obj.transform);
                    }
                }
            }
        }
        return targets;
    }

    public void DrawAttackAreaGizmo(AdventurerController adventurer)
    {
#if UNITY_EDITOR
        if (adventurer.adventurerData == null) return;
        Handles.color = new Color(1f, 0.5f, 0f, 0.25f);
        Handles.DrawSolidArc(
            adventurer.transform.position,
            Vector3.up,
            Quaternion.Euler(0, -adventurer.currentAttackAngle / 2f, 0) * adventurer.virtualForward,
            adventurer.currentAttackAngle,
            adventurer.currentAttackRange
        );
#endif
    }

    private void DrawAttackAreaRuntime(AdventurerController adventurer)
    {
        if (adventurer.adventurerData == null) return;

        Color outline = adventurer.GizmoOutline == default ? new Color(1f, 0.4f, 0.2f, 1f) : adventurer.GizmoOutline;
        int segments = adventurer.GizmoSegments > 0 ? adventurer.GizmoSegments : 32;

        Vector3 origin = adventurer.transform.position;
        float radius = adventurer.currentAttackRange;
        float halfAngle = adventurer.currentAttackAngle * 0.5f;

        Vector3 forward = adventurer.virtualForward.sqrMagnitude > 0f ? adventurer.virtualForward.normalized : adventurer.transform.forward;

        float startDeg = -halfAngle;
        float endDeg = halfAngle;
        Vector3 prev = origin + Quaternion.Euler(0f, startDeg, 0f) * forward * radius;
        for (int i = 1; i <= segments; i++)
        {
            float t = (float)i / segments;
            float deg = Mathf.Lerp(startDeg, endDeg, t);
            Vector3 next = origin + Quaternion.Euler(0f, deg, 0f) * forward * radius;
            Debug.DrawLine(prev, next, outline, 0f, false);
            prev = next;
        }

        Vector3 left = origin + Quaternion.Euler(0f, startDeg, 0f) * forward * radius;
        Vector3 right = origin + Quaternion.Euler(0f, endDeg, 0f) * forward * radius;
        Debug.DrawLine(origin, left, outline, 0f, false);
        Debug.DrawLine(origin, right, outline, 0f, false);

        Debug.DrawLine(origin, origin + forward * radius, outline, 0f, false);
    }

    private void PlayAttackEffects(AdventurerController adventurer, Transform target)
    {
        var def = IsRanged(adventurer) ? adventurer.RangedEffect : adventurer.MeleeEffect;
        if (def == null) return;
        var ctx = new AttackEffectContext
        {
            attacker = adventurer.transform,
            target = target,
            kind = IsRanged(adventurer) ? AttackVisualKind.Ranged : AttackVisualKind.Melee,
            attackerMuzzle = adventurer.Muzzle
        };
        EffectPlaybackService.Instance.PlayAttackEffect(def, ctx);
    }

    private void PlaySelfAttackEffect(AdventurerController adventurer)
    {
        var def = IsRanged(adventurer) ? adventurer.RangedEffect : adventurer.MeleeEffect;
        if (def != null)
        {
            var ctx = new AttackEffectContext
            {
                attacker = adventurer.transform,
                target = null,
                kind = IsRanged(adventurer) ? AttackVisualKind.Ranged : AttackVisualKind.Melee,
                attackerMuzzle = adventurer.Muzzle
            };
            EffectPlaybackService.Instance.PlayAttackEffect(def, ctx);
        }

        var anim = adventurer.Animator;
        string trig = IsRanged(adventurer) ? adventurer.RangedTriggerName : adventurer.MeleeTriggerName;
        if (anim == null) { Debug.LogWarning("[AdvAttack] Animator=null"); return; }
        if (string.IsNullOrEmpty(trig)) { Debug.LogWarning("[AdvAttack] TriggerName empty"); return; }

        anim.SetTrigger(trig);
        Debug.Log($"[AdvAttack] Trigger sent: {trig}");
    }

    private void PlayTargetAttackEffect(AdventurerController adventurer, Transform target)
    {
        var def = IsRanged(adventurer) ? adventurer.RangedEffect : adventurer.MeleeEffect;
        if (def != null && target != null)
        {
            var ctx = new AttackEffectContext
            {
                attacker = adventurer.transform,
                target = target,
                kind = IsRanged(adventurer) ? AttackVisualKind.Ranged : AttackVisualKind.Melee,
                attackerMuzzle = adventurer.Muzzle
            };
            EffectPlaybackService.Instance.PlayAttackEffect(def, ctx);
        }
    }
}