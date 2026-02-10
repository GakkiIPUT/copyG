using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AdventurerDatabase", menuName = "Scriptable Objects/AdventurerDatabase")]
public class AdventurerDatabase : ScriptableObject
{
    // データベース内の冒険者リスト
    public List<AdventurerData> adventurerList;

    // 名前でデータを検索する関数
    public AdventurerData GetDataByName(string name)
    {
        return adventurerList.Find(data => data.adventurerName == name);
    }
}

[System.Serializable]
public enum AttackType { Single, Area, Multi, Split, Healer, AreaHealer }

[System.Serializable]
public enum TargetSelectMode { Nearest, LowestHP }

[System.Serializable]
public enum MultiAttackMode { SingleBase, AreaBase }

[System.Serializable]
public enum AdventurerDeathEffectType { Normal, Explosion }

[System.Serializable]
public class AdventurerData
{
    [Header("基本")]
    public string adventurerName;
    public int maxHP;
    public float moveSpeed;
    public int attackPower;
    public float attackRange;
    public int attackCount;
    public float attackCooldown;

    [Header("行動/スポーン")]
    public float patrolActionRange;
    public float patrolRange;
    public float spawnTime;
    public GameObject adventurerPrefab;

    [Header("ターゲット選択")]
    public List<string> targetTags;
    public TargetSelectMode targetMode = TargetSelectMode.Nearest;

    [Header("攻撃設定")]
    public AttackType attackType = AttackType.Single;
    public float attackAngle = 90f;

    [Header("マルチアタック")]
    public MultiAttackMode multiAttackMode = MultiAttackMode.SingleBase;
    public int multiAttackCount = 3;
    public float multiAttackDuration = 2f;
    public float multiAttackCooldown = 5f;

    [Header("フラグ")]
    public bool canMoveWhileAttacking = false;

    [Header("DP")]
    public int rewardDP = 10;

    [Header("死亡時効果")]
    public AdventurerDeathEffectType deathEffectType = AdventurerDeathEffectType.Normal;
    public float explosionRadius = 3f;
    public int explosionDamage = 20;

    // === 追加: ターゲティング優先度（Core優先 + Monster接近時に上書き） ===
    [Header("Targeting Override")]
    [Tooltip("この半径以内に Monster がいれば Core より優先")]
    public float targetMonsterOverrideRadius = 8f;

    [Tooltip("この半径以内に入った Monster は離れるまでハードロック")]
    public float targetMonsterHardEngageRadius = 4f;

    [Tooltip("Monster 検索に使う Layer (空=全Layer)")]
    public LayerMask targetMonsterLayer = 0;

    [Tooltip("ターゲット再評価間隔 (秒)")]
    public float targetRetargetInterval = 0.35f;

    [Tooltip("ロック解除の余剰距離 (ヒステリシス)")]
    public float targetDisengagePadding = 1.0f;

    // === 追加: 攻撃レンジGizmo ===
    [Header("Gizmo (SceneView)")]
    public bool gizmoShowAttackRange = true;
    public Color gizmoAttackRangeFill = new Color(1f, 0.3f, 0.1f, 0.45f);
    public Color gizmoAttackRangeOutline = new Color(1f, 0.4f, 0.2f, 0.9f);
    public int gizmoAttackArcSegments = 64;
}