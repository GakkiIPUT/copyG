using UnityEngine;

public class ForwardAnimationEvents : MonoBehaviour
{
    private const string DebugTag = "[WitchAttack]";

    private MonsterController FindController()
    {
        return GetComponentInParent<MonsterController>();
    }

    public void OnAttackShoot()
    {
        var ctrl = FindController();
        Debug.Log($"{DebugTag} Forward OnAttackShoot fired on '{name}', ctrl={(ctrl ? ctrl.name : "null")}");
        if (ctrl != null && ctrl.enabled) ctrl.OnAttackShoot();
        else Debug.LogWarning($"{DebugTag} MonsterController not found/enabled");
    }

    public void OnAttackHit()
    {
        var ctrl = FindController();
        Debug.Log($"{DebugTag} Forward OnAttackHit fired on '{name}', ctrl={(ctrl ? ctrl.name : "null")}");
        if (ctrl != null && ctrl.enabled) ctrl.OnAttackHit();
        else Debug.LogWarning($"{DebugTag} MonsterController not found/enabled");
    }
}