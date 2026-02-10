using UnityEngine;
using UnityEngine.AI;
using System.Collections;

    /// <summary>
    /// 冒険者のメイン制御クラス（移動 / ターゲット選択 / 攻撃ステート遷移など）
    /// パーシャル分割: Targeting / AttackState / ChaseState など
    /// </summary>
public partial class AdventurerController : MonoBehaviour
{
    // ============================================================
    // 冒険者設定（ScriptableObject から読み込み）
    // ============================================================
    [Header("冒険者設定")]
    public string adventurerName;
    public AdventurerDatabase adventurerDatabase;

    [HideInInspector] public AdventurerData adventurerData;
    [HideInInspector] public NavMeshAgent agent;
    [HideInInspector] public Transform target;

    // 仮想 Forward（回転補助等に利用予定）
    [HideInInspector] public Vector3 virtualForward = Vector3.forward;

    // ============================================================
    // ★ 現在ステータス（バフデバフ適用可 / 一部 Inspector 表示）
    // ScriptableObject の値を初期値としてコピーし、
    // バフ / デバフによりこの値を直接変更する設計。
    // ============================================================
    [Header("現在ステータス（戦闘用・バフデバフ適用可）")]
    [SerializeField] public int currentHP;
    [SerializeField] public int currentAttackPower;
    [SerializeField] public float currentAttackCooldown;

    // 基礎移動速度（ここ自体はデバフ前の値。実際に NavMeshAgent に渡す時は multiplier を掛ける）
    [SerializeField] public float currentMoveSpeed;

    [HideInInspector] public float currentAttackRange;
    [HideInInspector] public float currentAttackAngle;

    [HideInInspector] public int currentMultiAttackCount;
    [HideInInspector] public float currentMultiAttackDuration;
    [HideInInspector] public float currentMultiAttackCooldown;

    // ============================================================
    // ★ 移動速度（スロー / デバフ）関連
    // _slowMultiplier: 1f = 等速, 0.5f などにすることで低下
    // EffectiveMoveSpeed: 実際に NavMeshAgent.speed に適用する値
    // lastAppliedSpeed: 無駄な再設定を避けるため差分検知用
    // ============================================================
    private float _slowMultiplier = 1f;
    private Coroutine _slowCoroutine;
    public float EffectiveMoveSpeed => currentMoveSpeed * _slowMultiplier;
    private float lastAppliedSpeed = -1f;

    // HP管理（AdventurerHealth から同期）
    private AdventurerHealth health;

    // ============================================================
    // ★ ステート管理（Chase / Attack）
    // currentStateName はデバッグ用に現在の型名保持
    // ============================================================
    private AdventurerBaseState currentState;
    private AdventurerChaseState chaseState;
    private AdventurerAttackState attackState;
    private string currentStateName = "";

    // ============================================================
    // ★ 攻撃範囲に入ってから一拍置いて攻撃ステートへ遷移するための遅延ロジック
    // attackEnterDelay: 範囲に侵入→攻撃開始までの待機時間
    // attackEnterTimer: 現在範囲内に滞在している経過時間
    // isInAttackRange: 直前フレームで範囲内だったかどうか
    // ============================================================
    [HideInInspector] private float attackEnterDelay = 0.3f;
    private float attackEnterTimer = 0f;
    private bool isInAttackRange = false;


    [Header("Animation（Adventurer）")]
    [SerializeField] private Animator animator;
    [SerializeField] private string meleeTriggerName = "AttackMelee";
    [SerializeField] private string rangedTriggerName = "AttackRanged";

    public Animator Animator => animator;
    public string MeleeTriggerName => meleeTriggerName;
    public string RangedTriggerName => rangedTriggerName;


    // ============================================================
    // ★ 初期化
    // ScriptableObject からステータスをコピーし、Chase 状態で開始。
    // NavMeshAgent 速度を初期反映。
    // ============================================================
    void Start()
    {
        AdventurerRegistry.Register(this);

        adventurerData = adventurerDatabase.GetDataByName(adventurerName);
        if (adventurerData == null)
        {
            Debug.LogError($"[AdventurerController] {adventurerName} のデータが見つかりません");
            return;
        }

        agent = GetComponent<NavMeshAgent>();

        health = GetComponent<AdventurerHealth>();
        if (health == null)
        {
            Debug.LogError("[AdventurerController] AdventurerHealth が見つかりません");
            return;
        }

        CopyStatsFromScriptableObject();

        chaseState = new AdventurerChaseState();
        attackState = new AdventurerAttackState();
        currentState = chaseState;
        currentStateName = "Chase";

        virtualForward = transform.forward;

        Debug.Log("[AdventurerController] 初期化完了");
        UpdateMoveSpeedToAgent(true); // 初期速度強制反映
    }

    // ============================================================
    // ★ ScriptableObject → 現在ステータスへコピー
    // バフ / デバフ処理は currentXXX を直接変更する方針。
    // ============================================================
    private void CopyStatsFromScriptableObject()
    {
        currentAttackPower         = adventurerData.attackPower;
        currentAttackCooldown      = adventurerData.attackCooldown;
        currentMoveSpeed           = adventurerData.moveSpeed;

        currentAttackRange         = adventurerData.attackRange;
        currentAttackAngle         = adventurerData.attackAngle;

        currentMultiAttackCount    = adventurerData.multiAttackCount;
        currentMultiAttackDuration = adventurerData.multiAttackDuration;
        currentMultiAttackCooldown = adventurerData.multiAttackCooldown;
    }

    // ============================================================
    // ★ メインループ
    // HP同期 → ターゲット更新 → 状態遷移判定 → 状態処理 → 移動速度差分反映
    // ============================================================
    void Update()
    {
        if (adventurerData == null) return;

        // HP同期
        currentHP = health.GetCurrentHP();

        // ターゲット更新
        UpdateTarget();

        // ステート遷移
        CheckStateTransition();

        // ステート実行
        currentState?.Execute(this);

        // NavMeshAgent へ速度差分更新
        UpdateMoveSpeedToAgent();
    }

    // ============================================================
    // ★ NavMeshAgent.speed の更新（差分検知付き）
    // 有効速度 = 基礎速度 * スロー倍率
    // 差分なしなら何もしないことで負荷軽減。
    // force=true の場合は差分無視して再設定。
    // ============================================================
    private void UpdateMoveSpeedToAgent(bool force = false)
    {
        if (agent == null) return;

        float applied = EffectiveMoveSpeed;
        if (!force && Mathf.Approximately(lastAppliedSpeed, applied)) return;

        agent.speed = applied;
        lastAppliedSpeed = applied;

        Debug.Log($"[AdventurerController] 有効移動速度更新 → {applied:F2} (base:{currentMoveSpeed:F2} x slow:{_slowMultiplier:F2})");
    }

    // ============================================================
    // ★ 移動速度デバフ適用
    // multiplier: 0～1 にクランプ。duration <= 0 なら永続（上書き解除は別途新規適用や死亡時などで）。
    // 既存コルーチンがあれば停止し、新しい効果に置き換える。
    // ============================================================
    public void ApplyMoveSpeedDebuff(float multiplier, float duration)
    {
        multiplier = Mathf.Clamp(multiplier, 0f, 1f);
        Debug.Log($"[AdventurerController] Slow受信 multiplier={multiplier:F2}, duration={(duration > 0f ? duration.ToString("F2") : "perm")}");

        if (_slowCoroutine != null)
        {
            StopCoroutine(_slowCoroutine);
            _slowCoroutine = null;
        }

        if (duration <= 0f)
        {
            _slowMultiplier = multiplier;
            UpdateMoveSpeedToAgent(true);
        }
        else
        {
            _slowCoroutine = StartCoroutine(SlowRoutine(multiplier, duration));
        }
    }

    // ============================================================
    // ★ スロー効果コルーチン
    // 指定時間だけ倍率を適用し、その後 1f（通常）へ戻す。
    // ============================================================
    private IEnumerator SlowRoutine(float multiplier, float duration)
    {
        _slowMultiplier = multiplier;
        UpdateMoveSpeedToAgent(true);
        yield return new WaitForSeconds(duration);
        _slowMultiplier = 1f;
        UpdateMoveSpeedToAgent(true);
        Debug.Log("[AdventurerController] Slow解除");
    }

    // ============================================================
    // ★ ステート変更
    // 同一ステートへの再設定 / null は無視。
    // ============================================================
    public void ChangeState(AdventurerBaseState newState)
    {
        if (currentState == newState || newState == null) return;
        currentState = newState;
        currentStateName = newState.GetType().Name;
    }

    // ============================================================
    // ★ ターゲット更新
    // 1) ターゲットオーバーライド（Monster優先ロジック）を先に評価
    // 2) 既に target 確定済みなら終了
    // 3) Data.targetTags の順に最近傍検索（XZ距離）
    // ============================================================
    private void UpdateTarget()
    {
        ReplacePreferredTarget(); // パーシャル: Targeting 側で定義

        if (target != null) return;

        foreach (string tag in adventurerData.targetTags)
        {
            GameObject[] candidates = GameObject.FindGameObjectsWithTag(tag);
            if (candidates.Length == 0) continue;

            Transform nearest = null;
            float bestDist = Mathf.Infinity;

            foreach (GameObject obj in candidates)
            {
                float dist = DistXZ_Internal(transform.position, obj.transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    nearest = obj.transform;
                }
            }

            if (nearest != null)
            {
                target = nearest;
                return;
            }
        }
    }

    // ============================================================
    // ★ 攻撃遅延付きステート遷移ロジック
    // 範囲に侵入した瞬間にタイマー初期化 → 一定時間経過後に AttackState へ
    // 範囲外へ出たらタイマーとフラグをリセット、ChaseState に戻る。
    // ============================================================
    private void CheckStateTransition()
    {
        if (target == null)
        {
            // ターゲット喪失 → 追跡停止
            agent?.SetDestination(transform.position);
            ChangeState(chaseState);
            isInAttackRange = false;
            attackEnterTimer = 0f;
            return;
        }

        float distance = DistXZ_Internal(transform.position, target.position);
        bool nowInRange = distance <= currentAttackRange;

        if (nowInRange)
        {
            // 範囲に入った瞬間
            if (!isInAttackRange)
            {
                attackEnterTimer = 0f;
                isInAttackRange = true;
            }

            // 滞在時間加算
            attackEnterTimer += Time.deltaTime;

            // 遅延経過後に攻撃ステートへ移行
            if (attackEnterTimer >= attackEnterDelay)
                ChangeState(attackState);
            else
                ChangeState(chaseState); // まだ「一拍置き中」
        }
        else
        {
            // 範囲外へ離脱 → リセット
            isInAttackRange = false;
            attackEnterTimer = 0f;
            ChangeState(chaseState);
        }
    }

    // ============================================================
    // ★ Gizmo 表示（攻撃範囲など）
    // AttackState に描画委譲。個別半径表示はパーシャル側 CallAttackRangeGizmo()。
    // ============================================================
    private void OnDrawGizmosSelected()
    {
        if (adventurerData == null) return;
        if (attackState == null) attackState = new AdventurerAttackState();
        attackState.DrawAttackAreaGizmo(this);
        CallAttackRangeGizmo(); // パーシャル側
    }

    // ============================================================
    // ★ OnValidate
    // Inspector 上で名前変更された時などに DB から再取得し値を再コピー。
    // 速度も強制反映（Editor で数値確認しやすくする意図）。
    // ============================================================
    private void OnValidate()
    {
        if (adventurerDatabase != null && !string.IsNullOrEmpty(adventurerName))
        {
            var data = adventurerDatabase.GetDataByName(adventurerName);
            if (data != null)
            {
                adventurerData = data;
                CopyStatsFromScriptableObject();
                UpdateMoveSpeedToAgent(true);
            }
        }
    }

    // ============================================================
    // ★ 登録解除（OnDisable / OnDestroy 両方で安全に呼ぶ）
    // ============================================================
    private void OnDisable()
    {
        AdventurerRegistry.Unregister(this);
    }

    private void OnDestroy()
    {
        AdventurerRegistry.Unregister(this);
    }

    // ============================================================
    // ★ 距離計算補助 (XZ 平面)
    // 3D 高低差を無視した水平距離での最近傍判定に利用。
    // ============================================================
    private static float DistXZ_Internal(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x;
        float dz = a.z - b.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }
}

public partial class AdventurerController : MonoBehaviour
{
    [Header("攻撃エフェクト/SE（Adventurer）")]
    [SerializeField] private AttackEffectDefinition meleeEffect;
    [SerializeField] private AttackEffectDefinition rangedEffect;
    [SerializeField] private Transform muzzle;      // 弓/杖/銃口など
    [SerializeField] private bool useRangedEffects; // 常時遠距離演出

    // State から参照するためのプロパティ
    public AttackEffectDefinition MeleeEffect => meleeEffect;
    public AttackEffectDefinition RangedEffect => rangedEffect;
    public Transform Muzzle => muzzle;
    public bool UseRangedEffects => useRangedEffects;
}

public partial class AdventurerController : MonoBehaviour
{
    // 既存フィールド・プロパティ...

    // ===== ここから追加: アニメーションイベント受け取り =====

    // 近接ヒットタイミングで呼ぶ
    public void OnAttackHit()
    {
        if (target == null) { PlaySelfEffectOnly(); return; }

        // ダメージ適用（IDamageable優先）
        var d = target.GetComponentInParent<IDamageable>();
        if (d == null) d = target.GetComponent<IDamageable>();
        if (d == null) d = target.GetComponentInChildren<IDamageable>();
        d?.TakeDamage(currentAttackPower);

        // 演出：対象側
        var def = UseRangedEffects || Muzzle != null ? RangedEffect : MeleeEffect;
        if (def != null)
        {
            var ctx = new AttackEffectContext
            {
                attacker = transform,
                target = target,
                kind = (UseRangedEffects || Muzzle != null) ? AttackVisualKind.Ranged : AttackVisualKind.Melee,
                attackerMuzzle = Muzzle
            };
            EffectPlaybackService.Instance.PlayAttackEffect(def, ctx);
        }
    }

    // 射撃タイミングで呼ぶ
    public void AOnAttackShoot()
    {
        // 自分側演出（マズルフラッシュなど）
        var def = UseRangedEffects || Muzzle != null ? RangedEffect : MeleeEffect;
        if (def != null)
        {
            var self = new AttackEffectContext
            {
                attacker = transform,
                target = null,
                kind = (UseRangedEffects || Muzzle != null) ? AttackVisualKind.Ranged : AttackVisualKind.Melee,
                attackerMuzzle = Muzzle
            };
            EffectPlaybackService.Instance.PlayAttackEffect(def, self);
        }

        // 簡易：現在ターゲットが居れば対象側演出＋ダメージ（弾道処理が無ければこれで十分）
        if (target != null)
        {
            var d = target.GetComponentInParent<IDamageable>();
            if (d == null) d = target.GetComponent<IDamageable>();
            if (d == null) d = target.GetComponentInChildren<IDamageable>();
            d?.TakeDamage(currentAttackPower);

            var hit = new AttackEffectContext
            {
                attacker = transform,
                target = target,
                kind = AttackVisualKind.Ranged,
                attackerMuzzle = Muzzle
            };
            if (def != null) EffectPlaybackService.Instance.PlayAttackEffect(def, hit);
        }
    }

    private void PlaySelfEffectOnly()
    {
        var def = UseRangedEffects || Muzzle != null ? RangedEffect : MeleeEffect;
        if (def == null) return;
        var ctx = new AttackEffectContext
        {
            attacker = transform,
            target = null,
            kind = (UseRangedEffects || Muzzle != null) ? AttackVisualKind.Ranged : AttackVisualKind.Melee,
            attackerMuzzle = Muzzle
        };
        EffectPlaybackService.Instance.PlayAttackEffect(def, ctx);
    }
}
