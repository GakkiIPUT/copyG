using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "MonsterDatabase", menuName = "Scriptable Objects/MonsterDatabase")]
public class MonsterDatabase : ScriptableObject
{
    public List<MonsterData> monsterList;

    /// <summary>互換用：名前でデータを取得</summary>
    public MonsterData GetDataByname(string name)
    {
        return monsterList.Find(data => data.monsterName == name);
    }

    /// <summary>推奨：名前でデータを取得</summary>
    public MonsterData GetDataByName(string name) => GetDataByname(name);
}

// 死亡時に発動する効果の種類（拡張版）
public enum DeathEffectType
{
    None = 0,              // 何もしない
    Explosion,             // 死亡地点中心に敵へダメージ
    HealAllies,            // 周囲の味方モンスターを回復
    BuffAlliesAttack,      // 周囲の味方モンスターの攻撃力アップ
    BuffAlliesSpeed,       // 周囲の味方モンスターの移動速度アップ
    SlowEnemies,           // 周囲の敵（冒険者）の移動速度ダウン
    PoisonSwamp,           // 毒沼を生成（上にいる敵へ継続ダメージ）
    PermanentBuffLegacy    // 既存の deathSpeed/deathAttack を使う恒久バフ（互換用）
}

[System.Serializable]
public class MonsterData
{
    [Header("Basic Info")]
    [Tooltip("モンスター表示名（DBキー）。MonsterController.monsterName と一致させます。")]
    public string monsterName;  // モンスターの名前
    [Tooltip("最大体力（HP）。")]
    public int maxHP;           // 最大HP
    [Tooltip("基礎移動速度（m/s）。")]
    public float moveSpeed;     // 移動速度

    [Header("Attack")]
    [Tooltip("基礎攻撃力（1ヒットあたりのダメージ）。")]
    public int attackPower;     // 攻撃力
    [Tooltip("攻撃範囲の半径²（m²）。描画/一部判定では √attackRange を用いて半径に変換します。")]
    public float attackRange;   // 攻撃範囲の半径
    [Range(0, 360), Tooltip("攻撃扇形の角度（度）。360 で全周。")]
    public float attackAngle = 360f; // 攻撃範囲の扇形角度（度）
    [Tooltip("1回の攻撃でのヒット回数（多段）。")]
    public int attackCount;     // 攻撃回数
    [Tooltip("攻撃クールタイム（秒）。")]
    public float attackCooldown;// 攻撃クールタイム

    [Header("PlaneAttack")]
    [Min(0.01f), Tooltip("板（Plane/Quad）の前後長（m）。")]
    public float planeLength = 2.0f;
    [Min(0.01f), Tooltip("板の幅（m）。数式判定では半径として thickness/2 を加算して近似。")]
    public float planeThickness = 0.4f;
    [Tooltip("発射時のローカルオフセット（モンスターのTransform基準）。")]
    public Vector3 planeLocalSpawnOffset = new Vector3(0f, 0.5f, 0.6f);
    [Min(0.01f), Tooltip("Plane の前進速度（m/s）。")]
    public float planeSpeed = 12f;
    [Min(0f), Tooltip("保険用の最大寿命（秒）。攻撃半径（√attackRange）に達したら先に消える。")]
    public float planeMaxLifetime = 1.5f;
    [Tooltip("同一ターゲットへの多段ヒットを抑止する（true 推奨）。")]
    public bool planeHitOncePerTarget = true;
    [Min(0f), Tooltip("ターゲット個別半径が無い場合のデフォルト当たり半径（m）。")]
    public float planeTargetHitRadiusDefault = 0.35f;
    [Tooltip("生成/ヒット/境界到達などのログ出力。")]
    public bool planeDebugLog = false;
    [Tooltip("Gizmosで攻撃円・線分・厚み膨張の可視化を行う（エディタ時）。")]
    public bool planeGizmoPreview = false;

    [Header("Patrol")]
    [Tooltip("巡回行動範囲の半径（スポーン地点基準）。")]
    public float patrolActionRange;  // 巡回行動範囲の半径
    [Range(0, 360), Tooltip("巡回行動範囲の扇形角度（度）。")]
    public float patrolActionAngle = 360f; // 巡回行動範囲の扇形角度（度）

    [Tooltip("索敵範囲の半径（現在位置基準）。")]
    public float patrolRange;   // 索敵範囲の半径
    [Range(0, 360), Tooltip("索敵範囲の扇形角度（度）。")]
    public float patrolAngle = 360f; // 索敵範囲の扇形角度（度）

    [Header("Spawn")]
    [Tooltip("スポーンまでの待機時間（秒）。")]
    public float spawnTime;     // スポーンまでの時間
    [Tooltip("このモンスターに対応するプレハブ。")]
    public GameObject monsterPrefab; // このモンスターに対応するPrefab

    [Header("Alive Effect")]
    [Tooltip("生存中に発動する効果の範囲半径（m）。")]
    public float aliveEffectCircle; //生存効果の範囲円
    
    //Heal
    [Tooltip("生存時に味方へ与える回復量（1回あたり）。")]
    public int aliveHealAmount;　//回復量
    [Tooltip("回復の繰り返し回数。0以下で無限。")]
    public int aliveHealRepeatCount;
    [Tooltip("回復間隔（秒）。")]
    public float aliveHealInterval;

    //Speed
    [Tooltip("生存時に与える移動速度ボーナス（m/s、加算）。")]
    public float aliveSpeed;

    //Attack
    [Tooltip("生存時に与える攻撃力ボーナス（加算）。")]
    public float aliveAttack;

    [Header("Death Effect")]
    [Tooltip("死亡時に発動する効果の種類。")]
    public DeathEffectType deathEffectType = DeathEffectType.None;  // 死亡時効果の種類

    [Min(0f), Tooltip("死亡時効果の範囲半径（m）。")]
    public float deathEffectCircle = 0f;    // 共通の効果範囲（半径）
    
    // 既存：恒久バフ用の量（攻撃/速度）
    [Tooltip("死亡時に味方へ配る移動速度ボーナス（m/s、加算）。")]
    public float deathSpeed;               // 味方に配る移動速度ボーナス量
    [Tooltip("死亡時に味方へ配る攻撃力ボーナス（加算）。")]
    public float deathAttack;              // 味方に配る攻撃力ボーナス量

    // 爆発ダメージ（敵用）
    [Tooltip("爆発で与える固定ダメージ（対象：冒険者）。")]
    public int deathExplosionDamage = 0;   // 爆発で与えるダメージ

    // 味方回復
    [Tooltip("周囲の味方モンスターを回復する量（単発）。")]
    public int deathHealAmount = 0;        // 周囲の味方モンスターを何点回復するか（単発）

    // 味方攻撃バフ
    [Tooltip("攻撃バフの持続時間（秒）。0以下で永続（恒久）。")]
    public float deathBuffAttackDuration = 0f; // 攻撃バフの持続時間（秒）。0以下なら永続（恒久）。

    // 味方速度バフ
    [Tooltip("速度バフの持続時間（秒）。0以下で永続（恒久）。")]
    public float deathBuffSpeedDuration = 0f;  // 速度バフの持続時間（秒）。0以下なら永続（恒久）。

    // 敵スロー（移動速度低下）
    [Range(0f, 1f), Tooltip("移動速度倍率。0.5 で半分の速度に低下。")]
    public float deathSlowMultiplier = 1f;     // 0.5 = 50% にスロー
    [Tooltip("スローの持続時間（秒）。0以下なら永続（解除しない）。")]
    public float deathSlowDuration = 0f;       // スローの持続時間（秒）。0以下なら永続（解除しない）。

    // 毒沼（プレハブ必須）
    [Tooltip("生成する毒沼プレハブ（IsTrigger の Collider 必須）。")]
    public GameObject deathPoisonSwampPrefab;  // 生成する毒沼プレハブ
    [Tooltip("毒沼の寿命（秒）。0以下で永続。")]
    public float deathPoisonSwampDuration = 0f;    // 毒沼の寿命（秒）
    [Tooltip("毒沼の1ティックあたりのダメージ量。")]
    public int deathPoisonDamagePerTick = 0;       // 1ティックあたりのダメージ
    [Tooltip("毒ダメージのティック間隔（秒）。")]
    public float deathPoisonTickInterval = 1f;     // ダメージ間隔（秒）
    [Tooltip("生成する速度低下水たまりプレハブ（Sprite など）。")]
    public GameObject deathSlowPuddlePrefab;
    [Tooltip("水たまりの寿命（秒）。0以下で永続。")]
    public float deathSlowPuddleDuration = 0f;
    [Range(0f, 1f), Tooltip("水たまりによる速度倍率（0.5 で半分）。")]
    public float deathSlowPuddleMultiplier = 0.5f;
    [Tooltip("適用デバフの持続（秒）。0以下で永続。")]
    public float deathSlowPuddleDebuffDuration = 0f;
    /// <summary>
    /// インスタンス用の浅いコピーを返します（共有アセットを書き換えないため）。
    /// </summary>
    public MonsterData Clone()
    {
        return (MonsterData)this.MemberwiseClone();
    }
}



//using UnityEngine;
//using System.Collections.Generic;

//[CreateAssetMenu(fileName = "MonsterDatabase", menuName = "Scriptable Objects/MonsterDatabase")]
//public class MonsterDatabase : ScriptableObject
//{
//    public List<MonsterData> monsterList;

//    public MonsterData GetDataByname(string name)
//    {
//        return monsterList.Find(data => data.monsterName == name);
//    }
//}

//public enum DeathEffectType
//{
//    None,   // なし
//    Heal,   // 回復
//    Slow,   // 鈍足
//    Poison  // 毒
//}

//[System.Serializable]
//public class MonsterData
//{
//    public string monsterName;
//    public int maxHP;
//    public float moveSpeed;

//    public int attackPower;
//    public float attackRange;
//    // 攻撃範囲の扇形角度（度）
//    [Range(0, 360)]
//    public float attackAngle = 360f;
//    public int attackCount;
//    public float attackCooldown;

//    public float patrolActionRange;
//    // 巡回行動範囲の扇形角度（度）
//    [Range(0, 360)]
//    public float patrolActionAngle = 360f;

//    public float patrolRange;
//    // 索敵範囲の扇形角度（度）
//    [Range(0, 360)]
//    public float patrolAngle = 360f;

//    public float spawnTime;
//    public GameObject monsterPrefab;

//    public DeathEffectType deathEffectType = DeathEffectType.None;

//    public bool enableEffectRange = false;
//    public float effectRange = 0f;
//    public bool enableEffectDuration = false;
//    public float effectDuration = 0f;
//    public GameObject deathEffectPrefab;

//    // Heal専用
//    public int healAmount = 20;
//    public int healRepeatCount = 1;
//    public float healInterval = 1f;

//    // Slow専用
//    public float slowValue = 0.5f;
//    public bool useSlowDuration = false;
//    public float slowDuration = 3f;

//    // Poison専用
//    public int poisonDamage = 5;
//    public int poisonTickCount = 3;
//    public float poisonInterval = 1f;
//}


////----------------------------設定未完成　№1
////using UnityEngine;
////using System.Collections.Generic;

////[CreateAssetMenu(fileName = "MonsterDatabase", menuName = "Scriptable Objects/MonsterDatabase")]
////public class MonsterDatabase : ScriptableObject
////{
////    public List<MonsterData> monsterList;

////    public MonsterData GetDataByname(string name)
////    {
////        return monsterList.Find(data => data.monsterName == name);
////    }
////}

////public enum DeathEffectType
////{
////    None,   // なし
////    Heal,   // 回復
////    Slow,   // 鈍足
////    Poison  // 毒
////}

////[System.Serializable]
////public class MonsterData
////{
////    //[Header("基本情報")]
////    public string monsterName;
////    public int maxHP;
////    public float moveSpeed;
////    public int attackPower;
////    public float attackRange;
////    public int attackCount;
////    public float attackCooldown;

////    //[Header("索敵・巡回")]
////    public float patrolActionRange;
////    public float patrolRange;

////    //[Header("スポーン情報")]
////    public float spawnTime;
////    public GameObject monsterPrefab;

////    //[Header("死亡時の効果")]
////    public DeathEffectType deathEffectType = DeathEffectType.None;

////    // 共通設定
////    public bool enableEffectRange = false;
////    public float effectRange = 0f;
////    public bool enableEffectDuration = false;
////    public float effectDuration = 0f;
////    public GameObject deathEffectPrefab;

////    // Heal専用
////    public int healAmount = 20;

////    // Slow専用
////    [Range(0f, 1f)] public float slowFactor = 0.5f;

////    // Poison専用
////    public int poisonDamagePerTick = 5;
////    public float poisonTickInterval = 1f;
////}
////---------------------------------
////using UnityEngine;
////using System.Collections.Generic;

////[CreateAssetMenu(fileName = "MonsterDatabase", menuName = "Scriptable Objects/MonsterDatabase")]
////public class MonsterDatabase : ScriptableObject
////{
////    public List<MonsterData> monsterList;

////    public MonsterData GetDataByname(string name)
////    {
////        return monsterList.Find(data => data.monsterName == name);
////    }
////}

////// 死亡時に発動する効果の種類
////public enum DeathEffectType
////{
////    None,       // 何も起こらない
////    Heal,       // 範囲回復
////    Slow,       // 範囲鈍足
////    Poison      // 範囲毒ダメージ
////}


////// モンスター1体の定義データ
////[System.Serializable]
////public class MonsterData
////{
////    [Header("基本情報")]
////    public string monsterName;              // モンスターの名前
////    public int maxHP;                       // 最大HP
////    public float moveSpeed;                 // 移動速度
////    public int attackPower;                 // 攻撃力
////    public float attackRange;               // 攻撃範囲
////    public int attackCount;                 // 攻撃回数
////    public float attackCooldown;            // 攻撃のクールタイム

////    [Header("索敵・巡回")]
////    public float patrolActionRange;         // 巡回中の行動範囲（スポーン地点基準）
////    public float patrolRange;               // 索敵範囲の円の半径

////    [Header("スポーン情報")]
////    public float spawnTime;                 // スポーンまでの時間
////    public GameObject monsterPrefab;        // このモンスターに対応するプレハブ

////    [Header("死亡時の効果")]
////    public DeathEffectType deathEffectType = DeathEffectType.None;  // 死亡時の効果種類

////    [Header("効果範囲（半径）")]
////    public bool enableEffectRange = false;      // 効果範囲を使うか
////    [Tooltip("効果範囲（半径）")] public float effectRange = 0f;

////    [Header("効果持続時間（秒）")]
////    public bool enableEffectDuration = false;   // 効果の持続時間を使うか
////    [Tooltip("効果持続時間（秒）")] public float effectDuration = 0f;

////    [Header("死亡時に再生するエフェクトのPrefab（任意）")]
////    [Tooltip("死亡時に再生するエフェクトのPrefab（任意）")]
////    public GameObject deathEffectPrefab;    // 爆発・毒霧などのビジュアル演出
////}



////-------------------------------------死亡時効果追加前

////using UnityEngine;
////using System.Collections.Generic;

////[CreateAssetMenu(fileName = "MonsterDatabase", menuName = "Scriptable Objects/MonsterDatabase")]
////public class MonsterDatabase : ScriptableObject
////{
////    public List<MonsterData> monsterList;

////    public MonsterData GetDataByname(string name)
////    {
////        return monsterList.Find(data => data.monsterName == name);
////    }
////}

////[System.Serializable]
////public class MonsterData
////{
////    public string monsterName;        // モンスターの名前
////    public int maxHP;                 // 最大HP
////    public float moveSpeed;           // 移動速度
////    public int attackPower;           // 攻撃力
////    public float attackRange;         // 攻撃範囲
////    public int attackCount;           // 攻撃回数
////    public float attackCooldown;      // 攻撃のクールタイム
////    public float patrolActionRange;   // 巡回中行動範囲
////    public float patrolRange;         // 索敵範囲の円の半径
////    public float spawnTime;           // スポーンまでの時間
////    public GameObject monsterPrefab;  // このモンスターに対応するプレハブ
////}