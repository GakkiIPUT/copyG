using UnityEngine;

public enum AttackVisualKind
{
    Melee,
    Ranged
}

public enum EffectAnchor
{
    SelfCenter,     // 自分の中心（例：足元/胴体）
    SelfMuzzle,     // 自分の発射点（Transform 指定）
    TargetCenter,   // 対象の中心（例：被弾エフェクト）
    TargetFeet      // 対象の足元
}

[CreateAssetMenu(fileName = "AttackEffectDefinition", menuName = "Scriptable Objects/AttackEffectDefinition")]
public class AttackEffectDefinition : ScriptableObject
{
    [Header("可視エフェクト")]
    public AttackVisualKind visualKind = AttackVisualKind.Melee;

    [Tooltip("Self 側に出すパーティクル等")]
    public GameObject selfEffectPrefab;

    [Tooltip("Target 側に出すパーティクル等")]
    public GameObject targetEffectPrefab;

    [Header("発生位置")]
    public EffectAnchor selfAnchor = EffectAnchor.SelfCenter;
    public EffectAnchor targetAnchor = EffectAnchor.TargetCenter;

    [Header("サウンド")]
    public AudioClip selfSE;
    public AudioClip targetSE;
    [Range(0f, 1f)] public float selfSEVolume = 1f;
    [Range(0f, 1f)] public float targetSEVolume = 1f;

    [Header("寿命 (秒)")]
    public float selfLifeTime = 2f;
    public float targetLifeTime = 2f;

    [Header("オフセット")]
    public Vector3 selfOffset;
    public Vector3 targetOffset;

    [Header("回転を合わせる")]
    public bool alignToForward = false;
}