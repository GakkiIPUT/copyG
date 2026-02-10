using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Effects;

/// <summary>
/// モンスターの移動、状態管理（パトロール／追跡／攻撃）、フェイシング（2D反転）、死亡時効果、回復オーラなど
/// ゲーム内挙動を統合的に制御するコンポーネント。
/// </summary>
public class MonsterController : MonoBehaviour
{
    /// <summary>このモンスターの表示名（MonsterDatabase 検索キー）。</summary>
    public string monsterName;
    /// <summary>モンスター情報を保持するデータベース。</summary>
    public MonsterDatabase monsterDatabase;

    /// <summary>狙っているターゲット（冒険者等）。</summary>
    public Transform target;
    /// <summary>現在適用中のモンスター定義データ。</summary>
    public MonsterData monsterData;

    /// <summary>スポーンしたワールド座標。</summary>
    public Vector3 spawnPoint;
    /// <summary>移動制御用の NavMeshAgent。回転制御は無効化して利用。</summary>
    public NavMeshAgent agent;

    /// <summary>現在のステート（基底）。</summary>
    private MonsterBaseState currentState;
    /// <summary>パトロール状態インスタンス。</summary>
    private MonsterPatrolState patrolState;
    /// <summary>追跡状態インスタンス。</summary>
    private MonsterChaseState chaseState;
    /// <summary>攻撃状態インスタンス。</summary>
    private MonsterAttackState attackState;

    /// <summary>進行方向計算時の微小しきい値。</summary>
    private const float HeadingEps = 1e-6f;
    /// <summary>前フレームの座標キャッシュ。</summary>
    private Vector3 _prevPos;
    /// <summary>外部から与えられる進行方向ヒント（XZ平面）。</summary>
    private Vector3 _headingHintXZ = Vector3.zero;
    /// <summary>計算済みの進行方向キャッシュ（XZ）。</summary>
    private Vector3 _headingCached = Vector3.forward;

    /// <summary>生存時回復効果ループのコルーチンハンドル。</summary>
    private Coroutine _aliveEffectCo;
    /// <summary>自身の HP 管理コンポーネント。</summary>
    private MonsterHealth _myHealth;

    /// <summary>生存／回復関連の詳細ログ出力を有効化。</summary>
    [SerializeField] private bool debugAliveHealLogs = false;
    /// <summary>開始時にテストダメージを与えるデバッグフラグ。</summary>
    [SerializeField] private bool debugDamageOnStart = false;
    /// <summary>テストダメージ量。</summary>
    [SerializeField] private int debugDamageAmount = 25;
    /// <summary>テストダメージ適用までの遅延秒数。</summary>
    [SerializeField] private float debugDamageDelay = 0.25f;

    /// <summary>回復ログ出力レベル（0〜2）。</summary>
    [SerializeField, Range(0, 2)] private int healLogLevel = 0;

    /// <summary>現在の移動速度（エージェントへ反映）。</summary>
    public float CurrentMoveSpeed { get; private set; }
    /// <summary>現在の攻撃力（バフ込み）。</summary>
    public int CurrentAttackPower { get; private set; }

    /// <summary>基礎移動速度（データから取得）。</summary>
    private float _baseMoveSpeed;
    /// <summary>基礎攻撃力（データから取得）。</summary>
    private int _baseAttackPower;

    /// <summary>生存サークルのチェック間隔。</summary>
    [SerializeField] private float aliveCheckInterval = 0.2f;
    /// <summary>生存サークルの次回チェックまでのタイマー。</summary>
    private float _aliveCheckTimer = 0f;
    /// <summary>生存オーラが現在有効かどうか。</summary>
    private bool _aliveAuraActive = false;

    /// <summary>死亡時永続バフによる移動速度加算（累積）。</summary>
    private float _permSpeedBonus = 0f;
    /// <summary>死亡時永続バフによる攻撃力加算（累積）。</summary>
    private int _permAttackBonus = 0;
    /// <summary>永続バフを付与したソースIDのセット（二重適用防止）。</summary>
    private HashSet<int> _deathBuffSources = new HashSet<int>();

    /// <summary>一時速度バフ加算（コルーチン適用中）。</summary>
    private float _tempSpeedBonus = 0f;
    /// <summary>一時攻撃バフ加算（コルーチン適用中）。</summary>
    private int _tempAttackBonus = 0;

    [Header("攻撃エフェクト/SE（Monster）")]
    /// <summary>近接攻撃の演出定義。</summary>
    [SerializeField] private AttackEffectDefinition meleeEffect;
    /// <summary>遠隔攻撃の演出定義。</summary>
    [SerializeField] private AttackEffectDefinition rangedEffect;
    /// <summary>射出開始位置（マズル）。</summary>
    [SerializeField] private Transform muzzle;
    /// <summary>遠隔エフェクトを使用するかどうか。</summary>
    [SerializeField] private bool useRangedEffects;

    [Header("Animation（Monster）")]
    /// <summary>アニメータ参照。</summary>
    [SerializeField] private Animator animator;
    /// <summary>近接攻撃のトリガー名。</summary>
    [SerializeField] private string meleeTriggerName = "AttackMelee";
    /// <summary>遠隔攻撃のトリガー名。</summary>
    [SerializeField] private string rangedTriggerName = "AttackRanged";

    [Header("Facing（Monster）")]
    /// <summary>移動方向へ向ける回転速度（deg/s）。2Dでは反転のみのため未使用。</summary>
    [SerializeField, Tooltip("移動方向へ向ける回転速度（deg/s）。2Dでは回転せず、左右反転のみ行う。")]
    private float facingTurnSpeed = 0f; // 2D反転のため未使用
    /// <summary>Animator の RootMotion 回転を無効化するフラグ。</summary>
    [SerializeField, Tooltip("AnimatorのRootMotionで回転が含まれる場合は無効化する。")]
    private bool disableAnimatorRootRotation = true;

    [Header("Sprite（Monster）")]
    /// <summary>スプライト描画用の SpriteRenderer。</summary>
    [SerializeField] private SpriteRenderer spriteRenderer;
    /// <summary>flipX ではなくスケール反転を用いるかどうか。</summary>
    [SerializeField] private bool useScaleFlip = false;

    [Header("Facing Options（2D）")]
    /// <summary>左右判定に Z 軸を用いるフラグ（横移動が Z の場合に使用）。</summary>
    [SerializeField, Tooltip("左右判定にZ軸を使う（横移動がZの場合にON）。通常はX軸。")]
    private bool facingByZAxis = false;
    /// <summary>スプライトのデフォルト向きが左のとき論理を反転するフラグ。</summary>
    [SerializeField, Tooltip("このモンスターのスプライトのデフォルト向きが左ならON（flipXの論理を反転）。")]
    private bool invertFacing = false;
    /// <summary>親階層に負の X スケールがある場合の補正フラグ。</summary>
    [SerializeField, Tooltip("親階層に負のXスケールがある場合に補正する。")]
    private bool compensateNegativeParentScale = true;

    /// <summary>初期回転（固定用）。</summary>
    private Quaternion _initialRotation = Quaternion.identity;
    /// <summary>最後に適用した flipX 状態。</summary>
    private bool _lastFlipX = false;

    /// <summary>アニメータ参照（読み取り専用プロパティ）。</summary>
    public Animator Animator => animator;
    /// <summary>近接攻撃のトリガー名（読み取り専用）。</summary>
    public string MeleeTriggerName => meleeTriggerName;
    /// <summary>遠隔攻撃のトリガー名（読み取り専用）。</summary>
    public string RangedTriggerName => rangedTriggerName;

    /// <summary>近接演出定義への参照（読み取り専用）。</summary>
    public AttackEffectDefinition MeleeEffect => meleeEffect;
    /// <summary>遠隔演出定義への参照（読み取り専用）。</summary>
    public AttackEffectDefinition RangedEffect => rangedEffect;
    /// <summary>射出開始位置（読み取り専用）。</summary>
    public Transform Muzzle => muzzle;
    /// <summary>遠隔エフェクト使用フラグ（読み取り専用）。</summary>
    public bool UseRangedEffects => useRangedEffects;

    /// <summary>デバッグログ識別用のタグ文字列。</summary>
    private const string DebugTag = "[WitchAttack]";

    /// <summary>
    /// 生存／回復関連のログを出力します。レベルに応じてフィルタされます。
    /// </summary>
    /// <param name="tag">任意のタグ文字列。</param>
    /// <param name="msg">メッセージ本文。</param>
    /// <param name="level">出力レベル（低いほど詳細）。</param>
    private void LogHeal(string tag, string msg, int level = 1)
    {
        bool enabled = (healLogLevel >= level) || debugAliveHealLogs;
        if (enabled) Debug.Log($"[AliveHeal]{tag} {msg}");
    }

    /// <summary>
    /// モンスターの状態を文字列に整形して返します（名前と HP を含む）。
    /// </summary>
    /// <param name="go">対象 GameObject。</param>
    /// <param name="ctrl">MonsterController。</param>
    /// <param name="hp">MonsterHealth。</param>
    /// <returns>可読な状態文字列。</returns>
    private static string MonStr(GameObject go, MonsterController ctrl, MonsterHealth hp)
    {
        if (ctrl == null) return $"{go.name}（Controllerなし）";
        if (hp == null) return $"{go.name}（{ctrl.monsterName}）HP ?/?";
        return $"{go.name}（{ctrl.monsterName}）HP {hp.CurrentHP}/{hp.MaxHP}";
    }

    /// <summary>進行方向ヒント（ワールド）を設定します（XZ平面に射影）。</summary>
    /// <param name="worldDir">ワールド方向ベクトル。</param>
    public void SetHeadingHint(Vector3 worldDir) => _headingHintXZ = new Vector3(worldDir.x, 0f, worldDir.z);
    /// <summary>現在位置の Y 高さ（固定値）。</summary>
    public float FixedY => transform.position.y;
    /// <summary>現在位置の XZ を 2D ベクトルとして返します。</summary>
    public Vector2 Pos2() => new Vector2(transform.position.x, transform.position.z);
    /// <summary>2D 座標（XZ）から 3D 位置へ設定します（Y は固定）。</summary>
    /// <param name="p">2D 座標。</param>
    public void SetPos2(Vector2 p) => transform.position = new Vector3(p.x, FixedY, p.y);
    /// <summary>スポーン位置の XZ を返します。</summary>
    public Vector2 Spawn2() => new Vector2(spawnPoint.x, spawnPoint.z);
    /// <summary>ターゲットの XZ を返します。未設定時は自身の位置。</summary>
    public Vector2 TargetPos2() => (target == null) ? Pos2() : new Vector2(target.position.x, target.position.z);
    /// <summary>2D の方向ベクトル（正規化）。</summary>
    public static Vector2 Dir2(Vector2 from, Vector2 to) { var d = to - from; return d.sqrMagnitude > 1e-12f ? d.normalized : Vector2.zero; }
    /// <summary>2D の距離。</summary>
    public static float Dist2(Vector2 a, Vector2 b) => Vector2.Distance(a, b);
    /// <summary>ベクトルの Y を 0 にしたフラット化（XZ）。</summary>
    private static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

    /// <summary>
    /// XZ 平面上の扇形内に点が入っているかを判定します。
    /// </summary>
    /// <param name="center">中心位置。</param>
    /// <param name="forward">前方ベクトル。</param>
    /// <param name="point">判定対象。</param>
    /// <param name="radius">半径。</param>
    /// <param name="angleDeg">角度（度）。</param>
    /// <returns>内側なら true。</returns>
    private static bool IsInsideSector2D(Vector3 center, Vector3 forward, Vector3 point, float radius, float angleDeg)
    {
        Vector3 to = Flat(point - center);
        float dist = to.magnitude;
        if (dist > radius) return false;
        if (angleDeg >= 359.9f) return true;
        Vector3 f = Flat(forward).normalized;
        if (f.sqrMagnitude < 1e-6f || to.sqrMagnitude < 1e-6f) return false;
        float ang = Vector3.Angle(f, to);
        return ang <= angleDeg * 0.5f;
    }

    /// <summary>
    /// 現在の進行方向候補（XZ）を算出します。NavMeshAgent の経路や速度、移動量、ターゲット方向などを基準に決定します。
    /// </summary>
    /// <returns>候補ベクトル（XZ）。</returns>
    private Vector3 ComputeHeadingCandidateXZ()
    {
        if (agent != null && agent.enabled && agent.hasPath)
        {
            var steer = agent.steeringTarget - transform.position;
            if (steer.sqrMagnitude > HeadingEps) return new Vector3(steer.x, 0f, steer.z).normalized;
        }
        if (agent != null && agent.enabled && agent.desiredVelocity.sqrMagnitude > HeadingEps)
            return new Vector3(agent.desiredVelocity.x, 0f, agent.desiredVelocity.z).normalized;
        if (agent != null && agent.enabled && agent.velocity.sqrMagnitude > HeadingEps)
            return new Vector3(agent.velocity.x, 0f, agent.velocity.z).normalized;
        if (_headingHintXZ.sqrMagnitude > HeadingEps) return _headingHintXZ.normalized;
        var disp = transform.position - _prevPos;
        if (disp.sqrMagnitude > HeadingEps) return new Vector3(disp.x, 0f, disp.z).normalized;
        if (target != null)
        {
            var to = target.position - transform.position;
            if (to.sqrMagnitude > HeadingEps) return new Vector3(to.x, 0f, to.z).normalized;
        }
        return Vector3.zero;
    }

    /// <summary>
    /// 進行方向キャッシュを即時更新します。候補が有効な場合に反映します。
    /// </summary>
    private void RefreshHeadingNow()
    {
        var cand = ComputeHeadingCandidateXZ();
        if (cand.sqrMagnitude > 1e-6f) _headingCached = cand;
    }

    /// <summary>
    /// MonsterData から基礎移動速度と攻撃力をキャッシュし、現在値を初期化します。
    /// </summary>
    private void CacheBaseStats()
    {
        _baseMoveSpeed = monsterData.moveSpeed;
        _baseAttackPower = monsterData.attackPower;
        CurrentMoveSpeed = _baseMoveSpeed;
        CurrentAttackPower = _baseAttackPower;
    }

    /// <summary>
    /// 生存オーラの範囲内に他のモンスターが存在するか判定します。
    /// </summary>
    /// <returns>存在すれば true。</returns>
    private bool HasOtherMonstersInAliveCircle()
    {
        if (monsterData == null) return false;
        float r = monsterData.aliveEffectCircle;
        if (r <= 0f) return false;
        Vector2 my = Pos2();
        float r2 = r * r;
        var monsters = GameObject.FindGameObjectsWithTag("Monster");
        foreach (var go in monsters)
        {
            if (go == gameObject) continue;
            var otherCtrl = go.GetComponent<MonsterController>();
            if (otherCtrl == null) continue;
            Vector2 op = new Vector2(go.transform.position.x, go.transform.position.z);
            if ((op - my).sqrMagnitude <= r2) return true;
        }
        return false;
    }

    /// <summary>
    /// 現在のバフ・オーラ状態から移動速度／攻撃力を再計算し、必要に応じて NavMeshAgent に反映します。
    /// </summary>
    private void RecomputeRuntimeStatsImmediate()
    {
        float newSpeed = _baseMoveSpeed + _permSpeedBonus + _tempSpeedBonus;
        int newAtk = _baseAttackPower + _permAttackBonus + _tempAttackBonus;
        if (_aliveAuraActive && monsterData != null)
        {
            newSpeed += Mathf.Max(0f, monsterData.aliveSpeed);
            newAtk += Mathf.Max(0, Mathf.RoundToInt(monsterData.aliveAttack));
        }
        bool speedChanged = !Mathf.Approximately(newSpeed, CurrentMoveSpeed);
        bool atkChanged = (newAtk != CurrentAttackPower);
        if (speedChanged || atkChanged)
        {
            CurrentMoveSpeed = newSpeed;
            CurrentAttackPower = newAtk;
            if (agent != null) agent.speed = CurrentMoveSpeed;
        }
    }

    /// <summary>
    /// 一定間隔で生存オーラの有無を更新し、ステータス再計算を行います。
    /// </summary>
    private void RecomputeRuntimeStatsIfNeeded()
    {
        _aliveCheckTimer -= Time.deltaTime;
        if (_aliveCheckTimer <= 0f)
        {
            _aliveCheckTimer = Mathf.Max(0.05f, aliveCheckInterval);
            _aliveAuraActive = HasOtherMonstersInAliveCircle();
            RecomputeRuntimeStatsImmediate();
            return;
        }
        RecomputeRuntimeStatsImmediate();
    }

    /// <summary>
    /// 初期化処理。データ取得、コンポーネント設定、ステート初期化、コルーチン開始などを行います。
    /// </summary>
    private void Start()
    {
        MonsterRegistry.Register(this);

        if (monsterDatabase == null)
        {
            Debug.LogWarning("[MonsterController] monsterDatabase が設定されていません。");
            enabled = false;
            return;
        }

        monsterData = monsterDatabase.GetDataByName(monsterName);
        if (monsterData == null)
        {
            Debug.LogWarning($"[MonsterController] '{monsterName}' に対応する MonsterData が見つかりません。");
            enabled = false;
            return;
        }

        Debug.Log($"[MonsterController] Data init: name={monsterData.monsterName}, deathEffectType={monsterData.deathEffectType}, deathCircle={monsterData.deathEffectCircle}, deathSpeed={monsterData.deathSpeed}, deathAttack={monsterData.deathAttack}");

        EnsureDeathEffectComponent();

        spawnPoint = transform.position;
        _prevPos = transform.position;

        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.updateRotation = false;   // 向きは自前で制御（ただし2Dは反転のみ）
            agent.angularSpeed = 0f;
        }

        if (animator != null && disableAnimatorRootRotation)
        {
            animator.applyRootMotion = false; // アニメ回転の影響を切る
        }

        // SpriteRenderer 自動取得（未設定対策）
        if (spriteRenderer == null)
        {
            // 実際に描画しているRendererを取得
            spriteRenderer = GetComponentInChildren<SpriteRenderer>(true);
            if (spriteRenderer == null)
                Debug.LogWarning("[MonsterController] SpriteRenderer が見つかりません。反転不可。");
        }

        _initialRotation = transform.rotation; // 回転固定

        CacheBaseStats();
        if (agent != null) agent.speed = CurrentMoveSpeed;

        _myHealth = GetComponentInChildren<MonsterHealth>();
        if (_myHealth != null)
        {
            _myHealth.Initialize(monsterData.maxHP);
            _myHealth.OnDamaged += HandleMonsterDamaged;
            _myHealth.OnDead += HandleMonsterDead;
        }

        if (debugDamageOnStart && _myHealth != null)
            StartCoroutine(DebugDamageOnce(_myHealth));

        patrolState = new MonsterPatrolState();
        chaseState = new MonsterChaseState();
        attackState = new MonsterAttackState();
        currentState = patrolState;

        Debug.Log("[MonsterController] 初期状態: MonsterPatrolState");

        var init = ComputeHeadingCandidateXZ();
        _headingCached = init.sqrMagnitude > 0f ? init : new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;

        if (monsterData.aliveEffectCircle > 0f && monsterData.aliveHealInterval > 0f)
            _aliveEffectCo = StartCoroutine(AliveEffectLoop());
    }

    /// <summary>
    /// 死亡時効果コンポーネントを必要に応じて自動追加します。
    /// </summary>
    private void EnsureDeathEffectComponent()
    {
        if (monsterData == null || monsterData.deathEffectType == DeathEffectType.None) return;
        var comp = GetComponent<MonsterDeathEffect>();
        if (comp == null)
        {
            gameObject.AddComponent<MonsterDeathEffect>();
            Debug.Log($"[MonsterController] MonsterDeathEffect を自動追加 (type={monsterData.deathEffectType})");
        }
    }

    /// <summary>
    /// Animator の現在ステート情報をログ出力します。
    /// </summary>
    private void LogAnimatorState()
    {
        if (animator == null || !animator.isInitialized)
        {
            Debug.Log($"{DebugTag} Animator not set/initialized");
            return;
        }
        var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        Debug.Log($"{DebugTag} Animator state: hash={stateInfo.fullPathHash}, normalizedTime={stateInfo.normalizedTime:F2}, loop={(stateInfo.loop?'Y':'N')}");
    }

    /// <summary>
    /// 毎フレームの更新。ポーズ処理、バフ再計算、ステート実行、向き更新、ターゲット探索、遷移判定等を行います。
    /// </summary>
    private void Update()
    {
        if (monsterData == null) return;

        // 進行状況ログ（毎秒程度に制限したければタイマーで間引き）
        Debug.Log($"{DebugTag} Update begin: name={monsterName}, target={(target ? target.name : "null")}, state={currentState?.GetType().Name}");
        LogAnimatorState();

        if (GamePauseManager.IsPaused)
        {
            if (agent != null && agent.enabled) agent.isStopped = true;
            Debug.Log($"{DebugTag} Paused → Update early return");
            return;
        }
        else
        {
            if (agent != null && agent.enabled && agent.isStopped) agent.isStopped = false;
        }

        // Attackホールドタイマー
        if (_attackHoldTimer > 0f)
        {
            _attackHoldTimer -= Time.deltaTime;
            if (_attackHoldTimer < 0f) _attackHoldTimer = 0f;
        }

        RecomputeRuntimeStatsIfNeeded();
        currentState?.Execute(this);

        RefreshHeadingNow();

        LockRotation();
        CacheFlipRequest();

        ApplyFacingFlip();
        LockRotation();

        FindTargetInPatrolRange(_headingCached);
        CheckStateTransition(_headingCached);
        _prevPos = transform.position;

        Debug.Log($"{DebugTag} Update end: state={currentState?.GetType().Name}, heading={_headingCached}");
    }

    /// <summary>
    /// LateUpdate 処理。アニメーション後に最終的な左右反転を適用します。
    /// </summary>
    private void LateUpdate()
    {
        ApplyFacingFlip();
    }

    /// <summary>
    /// 反転適用の要求をキャッシュします（しきい値で安定化、親スケール補正は適用しない段階）。
    /// </summary>
    private void CacheFlipRequest()
    {
        // 左右判定軸の選択
        float axis = facingByZAxis ? _headingCached.z : _headingCached.x;
        if (Mathf.Abs(axis) < 0.001f) return;

        bool faceLeft = axis < 0f;
        // スプライトのデフォルト向き補正
        if (invertFacing) faceLeft = !faceLeft;

        _lastFlipX = faceLeft;
    }

    /// <summary>
    /// スプライトの左右反転を適用します。flipX 方式またはスケール反転方式をサポート。
    /// 親階層の負スケールがある場合は補正します。
    /// </summary>
    private void ApplyFacingFlip()
    {
        if (spriteRenderer == null) return;

        if (!useScaleFlip)
        {
            // 親の負スケール補正（見かけの左右が逆になるのを防ぐ）
            if (compensateNegativeParentScale)
            {
                float parentSign = GetHierarchySignX(spriteRenderer.transform);
                if (parentSign < 0f)
                {
                    // 親が反転しているなら論理を反転
                    spriteRenderer.flipX = !_lastFlipX;
                    return;
                }
            }
            spriteRenderer.flipX = _lastFlipX;
        }
        else
        {
            var t = spriteRenderer.transform;
            var ls = t.localScale;
            float targetSign = _lastFlipX ? -1f : 1f;

            // 親の負スケールを考慮して子の符号を決める
            if (compensateNegativeParentScale)
            {
                float parentSign = GetHierarchySignX(t);
                targetSign *= (parentSign < 0f) ? -1f : 1f;
            }

            t.localScale = new Vector3(Mathf.Abs(ls.x) * targetSign, ls.y, ls.z);
        }
    }

    /// <summary>
    /// 階層の X スケール符号を積算して取得します（負スケールによる左右反転を検出）。
    /// </summary>
    /// <param name="t">起点トランスフォーム。</param>
    /// <returns>符号（+1 または -1）。</returns>
    private static float GetHierarchySignX(Transform t)
    {
        float sign = 1f;
        while (t != null)
        {
            sign *= Mathf.Sign(t.localScale.x);
            t = t.parent;
        }
        return sign;
    }

    /// <summary>
    /// 3D 回転を初期回転にロックします（2D 反転のみを意図）。
    /// </summary>
    private void LockRotation()
    {
        transform.rotation = _initialRotation;
    }

    /// <summary>
    /// 生存時回復効果のループを管理するコルーチン。繰り返し条件に応じて回復を配布します。
    /// </summary>
    private IEnumerator AliveEffectLoop()
    {
        yield return null;
        int repeats = monsterData.aliveHealRepeatCount;
        float interval = Mathf.Max(0.01f, monsterData.aliveHealInterval);
        var wait = new WaitForSeconds(interval);
        if (repeats <= 0)
        {
            while (isActiveAndEnabled) { ApplyAliveHealOnceXZ(); yield return wait; }
        }
        else
        {
            for (int i = 0; i < repeats && isActiveAndEnabled; i++)
            {
                ApplyAliveHealOnceXZ();
                yield return wait;
            }
        }
    }

    /// <summary>
    /// 一回分の生存時回復効果を、XZ 距離判定で周囲の味方へ適用します。
    /// </summary>
    private void ApplyAliveHealOnceXZ()
    {
        float radius = monsterData.aliveEffectCircle;
        if (radius <= 0f) return;
        Vector2 my = Pos2();
        float r2 = radius * radius;
        var monsters = GameObject.FindGameObjectsWithTag("Monster");
        foreach (var go in monsters)
        {
            if (go == gameObject) continue;
            var otherCtrl = go.GetComponent<MonsterController>();
            var otherHealth = go.GetComponentInChildren<MonsterHealth>();
            if (otherCtrl == null || otherCtrl.monsterData == null || otherHealth == null) continue;
            Vector2 op = new Vector2(go.transform.position.x, go.transform.position.z);
            if ((op - my).sqrMagnitude > r2) continue;
            int need = otherHealth.MaxHP - otherHealth.CurrentHP;
            int add = Mathf.Min(monsterData.aliveHealAmount, need);
            if (add > 0) otherHealth.Heal(add);
        }
    }

    /// <summary>
    /// 無効化時の後処理。登録解除、コルーチン停止、イベント購読解除を行います。
    /// </summary>
    private void OnDisable()
    {
        MonsterRegistry.Unregister(this);

        if (_aliveEffectCo != null) { StopCoroutine(_aliveEffectCo); _aliveEffectCo = null; }
        if (_myHealth != null)
        {
            _myHealth.OnDamaged -= HandleMonsterDamaged;
            _myHealth.OnDead -= HandleMonsterDead;
        }
    }

    /// <summary>
    /// 破棄時の後処理。登録解除、コルーチン停止、イベント購読解除を行います。
    /// </summary>
    private void OnDestroy()
    {
        MonsterRegistry.Unregister(this);

        if (_aliveEffectCo != null) { StopCoroutine(_aliveEffectCo); _aliveEffectCo = null; }
        if (_myHealth != null)
        {
            _myHealth.OnDamaged -= HandleMonsterDamaged;
            _myHealth.OnDead -= HandleMonsterDead;
        }
    }

    /// <summary>攻撃中に対象を固定するためのロック済みターゲット。</summary>
    private Transform _lockedTarget;
    /// <summary>攻撃状態の最低保持時間カウントダウン。</summary>
    private float _attackHoldTimer = 0f;
    /// <summary>攻撃状態の最低保持秒数。</summary>
    [SerializeField] private float attackMinHoldSeconds = 0.3f;

    /// <summary>
    /// パトロール範囲内の最適ターゲットを探索します。攻撃状態でロック中は上書きしません。
    /// </summary>
    /// <param name="fwd">現在の前方（XZ）。</param>
    private void FindTargetInPatrolRange(Vector3 fwd)
    {
        if (currentState == attackState && _lockedTarget != null)
        {
            // ロック中は維持（nullになったら通常探索へフォールバック）
            target = _lockedTarget;
            return;
        }

        float range = monsterData.patrolRange;
        float angle = monsterData.patrolAngle;
        GameObject[] adventurers = GameObject.FindGameObjectsWithTag("Adventurer");
        Transform nearest = null;
        float nearestDist = float.MaxValue;
        Vector2 my2 = Pos2();
        foreach (GameObject adv in adventurers)
        {
            Vector3 p = adv.transform.position;
            if (!IsInsideSector2D(transform.position, fwd, p, range, angle)) continue;
            float d = Vector2.Distance(my2, new Vector2(p.x, p.z));
            if (d < nearestDist) { nearestDist = d; nearest = adv.transform; }
        }
        if (nearest != target)
        {
            Debug.Log($"{DebugTag} Target set: {(nearest ? nearest.name : "null")} (dist={nearestDist:F2})");
        }
        target = nearest;
    }

    /// <summary>
    /// 状態遷移判定を行います。攻撃保持期間の制御、攻撃／追跡／パトロールの切り替えを管理します。
    /// </summary>
    /// <param name="fwd">現在の前方（XZ）。</param>
    private void CheckStateTransition(Vector3 fwd)
    {
        // Attackホールド期間中は状態維持（ターゲットが完全にnullなら抜ける）
        if (currentState == attackState)
        {
            if (_lockedTarget == null)
            {
                // ターゲット喪失 → Chaseへ
                if (currentState != chaseState) ChangeState(chaseState);
            }
            else if (_attackHoldTimer > 0f)
            {
                // 最低ホールド時間中は遷移しない
                Debug.Log($"{DebugTag} Attack hold active ({_attackHoldTimer:F2}s)");
                return;
            }
            // ホールド終了後は通常判定に続行
        }

        if (target == null)
        {
            if (currentState != patrolState) ChangeState(patrolState);
            Debug.Log($"{DebugTag} CheckState: target=null → Patrol");
            return;
        }

        Vector3 tp = target.position;
        float atkRadius = Mathf.Sqrt(monsterData.attackRange);
        bool inAttack = IsInsideSector2D(transform.position, fwd, tp, atkRadius, monsterData.attackAngle);
        bool inPatrol = IsInsideSector2D(transform.position, fwd, tp, monsterData.patrolRange, monsterData.patrolAngle);

        Debug.Log($"{DebugTag} CheckState: inAttack={inAttack}, inPatrol={inPatrol}, atkR={atkRadius:F2}, atkAng={monsterData.attackAngle}");

        if (inAttack) { if (currentState != attackState) ChangeState(attackState); }
        else if (inPatrol) { if (currentState != chaseState) ChangeState(chaseState); }
        else { if (currentState != patrolState) ChangeState(patrolState); }
    }

    /// <summary>
    /// 現在の MonsterData を返します（Chase／Attack ステートから参照）。
    /// </summary>
    /// <returns>MonsterData。</returns>
    public MonsterData GetMyData() => monsterData;

    /// <summary>
    /// パトロール状態へ遷移します（追跡からターゲット喪失時など）。
    /// </summary>
    public void ReturnToPatrol() => ChangeState(patrolState);

    /// <summary>
    /// ステートを変更します。攻撃状態遷移時はターゲットをロックし、アニメータへトリガーを送信します。
    /// </summary>
    /// <param name="newState">遷移先ステート。</param>
    public void ChangeState(MonsterBaseState newState)
    {
        if (newState == null || currentState == newState) return;
        var old = currentState?.GetType().Name;
        currentState = newState;
        Debug.Log($"{DebugTag} State change: {old} → {newState.GetType().Name}");

        if (newState == attackState)
        {
            _lockedTarget = target;               // 現在のターゲットをロック
            _attackHoldTimer = attackMinHoldSeconds;

            if (animator != null)
            {
                string trig = (UseRangedEffects || Muzzle != null) ? rangedTriggerName : meleeTriggerName;
                animator.SetTrigger(trig);
                Debug.Log($"{DebugTag} Animator trigger sent: {trig}");
                // 送信直後のパラメータとステートも確認
                LogAnimatorState();
            }
        }
        else
        {
            // Attackを抜けたらロック解除
            if (newState != attackState) _lockedTarget = null;
        }
    }

    /// <summary>
    /// デバッグ用の視覚化。パトロール／攻撃範囲の扇形を Handles で描画します（エディタのみ）。
    /// </summary>
    private void OnDrawGizmos()
    {
        if (monsterDatabase != null)
        {
            var data = monsterDatabase.GetDataByName(monsterName);
            if (data != null)
            {
                Vector3 centerAction = (spawnPoint == Vector3.zero ? transform.position : spawnPoint);
                Vector3 fwd = _headingCached;
#if UNITY_EDITOR
                void DrawSectorHandles(Vector3 c, Vector3 forward, float radius, float angleDeg, Color color)
                {
                    UnityEditor.Handles.color = color;
                    if (angleDeg >= 359.9f) { UnityEditor.Handles.DrawWireDisc(c, Vector3.up, radius); return; }
                    Vector3 basis = new Vector3(forward.x, 0f, forward.z).normalized;
                    float half = angleDeg * 0.5f;
                    Vector3 startDir = Quaternion.AngleAxis(-half, Vector3.up) * basis;
                    UnityEditor.Handles.DrawWireArc(c, Vector3.up, startDir, angleDeg, radius);
                    Vector3 endDir = Quaternion.AngleAxis(+half, Vector3.up) * basis;
                    UnityEditor.Handles.DrawLine(c, c + startDir * radius);
                    UnityEditor.Handles.DrawLine(c, c + endDir * radius);
                }
                DrawSectorHandles(centerAction, fwd, data.patrolActionRange, data.patrolActionAngle, Color.green);
                DrawSectorHandles(transform.position, fwd, data.patrolRange, data.patrolAngle, Color.blue);
                DrawSectorHandles(transform.position, fwd, Mathf.Sqrt(data.attackRange), data.attackAngle, Color.red);
#endif
            }
        }
    }

    /// <summary>
    /// デバッグ用：開始後に一度だけダメージを与えるコルーチン。
    /// </summary>
    /// <param name="h">対象の MonsterHealth。</param>
    private IEnumerator DebugDamageOnce(MonsterHealth h)
    {
        yield return new WaitForSeconds(debugDamageDelay);
        int before = h.CurrentHP;
        int dmg = Mathf.Max(1, debugDamageAmount);
        h.TakeDamage(dmg);
        Debug.Log($"[DebugDamage] {name} がテストダメージを受けた: {before} → {h.CurrentHP} (-{dmg})");
    }

    /// <summary>
    /// ダメージ受傷時のハンドラ（拡張用のフック）。
    /// </summary>
    /// <param name="damage">受けたダメージ量。</param>
    /// <param name="currentHp">現在 HP。</param>
    private void HandleMonsterDamaged(int damage, int currentHp) { }

    /// <summary>
    /// 死亡時のハンドラ。死亡効果の適用、移動停止、破棄を行います。
    /// </summary>
    private void HandleMonsterDead()
    {
        bool effectDone = false;
        var deathEff = GetComponent<MonsterDeathEffect>();
        if (monsterData != null && monsterData.deathEffectType != DeathEffectType.None)
        {
            if (deathEff != null)
            {
                deathEff.EmitDeathEffect(this);
                effectDone = true;
                LogDeathEffectSummary();
            }
            else
            {
                Debug.LogWarning($"[MonsterDeath] {monsterName} deathEffectType={monsterData.deathEffectType} だが MonsterDeathEffect が無いためフォールバック実行");
                FallbackDeathEffect();
                effectDone = true;
                LogDeathEffectSummary();
            }
        }
        else
        {
            Debug.Log($"[MonsterDeath] {monsterName} 死亡: 死亡時効果なし (DeathEffectType=None)");
        }

        if (!effectDone && deathEff != null)
            Debug.Log($"[MonsterDeath] {monsterName} DeathEffectType=None → 効果未適用");

        if (_aliveEffectCo != null) { StopCoroutine(_aliveEffectCo); _aliveEffectCo = null; }
        if (agent != null && agent.enabled) { agent.isStopped = true; agent.ResetPath(); }
        Destroy(gameObject);
    }

    /// <summary>
    /// 死亡時効果のフォールバック実装。Explosion／HealAllies／BuffAlliesAttack／BuffAlliesSpeed／SlowEnemies／PoisonSwamp／PermanentBuffLegacy を処理します。
    /// </summary>
    private void FallbackDeathEffect()
    {
        var data = monsterData;
        if (data == null) return;
        switch (data.deathEffectType)
        {
            case DeathEffectType.Explosion:
                if (data.deathEffectCircle > 0f && data.deathExplosionDamage > 0)
                {
                    Collider[] hits = Physics.OverlapSphere(transform.position, data.deathEffectCircle);
                    int applied = 0;
                    foreach (var col in hits)
                    {
                        var adv = col.GetComponent<AdventurerHealth>();
                        if (adv != null) { adv.TakeDamage(data.deathExplosionDamage); applied++; }
                    }
                    Debug.Log($"[DeathEffect/Fallback Explosion] targets={applied}");
                }
                break;
            case DeathEffectType.HealAllies:
                if (data.deathEffectCircle > 0f && data.deathHealAmount > 0)
                {
                    var all = GameObject.FindGameObjectsWithTag("Monster");
                    Vector2 c = Pos2();
                    float r2 = data.deathEffectCircle * data.deathEffectCircle;
                    int applied = 0;
                    foreach (var go in all)
                    {
                        if (go == gameObject) continue;
                        var hp = go.GetComponentInChildren<MonsterHealth>();
                        if (hp == null || hp.IsDead) continue;
                        Vector2 op = new Vector2(go.transform.position.x, go.transform.position.z);
                        if ((op - c).sqrMagnitude > r2) continue;
                        int need = hp.MaxHP - hp.CurrentHP;
                        if (need <= 0) continue;
                        int heal = Mathf.Min(data.deathHealAmount, need);
                        hp.Heal(heal); applied++;
                    }
                    Debug.Log($"[DeathEffect/Fallback HealAllies] healed={applied}");
                }
                break;
            case DeathEffectType.BuffAlliesAttack:
                if (data.deathEffectCircle > 0f && data.deathAttack > 0f)
                {
                    var all = GameObject.FindGameObjectsWithTag("Monster");
                    Vector2 c = Pos2();
                    float r2 = data.deathEffectCircle * data.deathEffectCircle;
                    int applied = 0;
                    int addAtk = Mathf.Max(0, Mathf.RoundToInt(data.deathAttack)); // 修正: float→int
                    float durationA = data.deathBuffAttackDuration;
                    int sourceId = gameObject.GetInstanceID();
                    foreach (var go in all)
                    {
                        if (go == gameObject) continue;
                        var ctrl = go.GetComponent<MonsterController>();
                        var hp = go.GetComponentInChildren<MonsterHealth>();
                        if (ctrl == null || hp == null || hp.IsDead) continue;
                        Vector2 op = new Vector2(go.transform.position.x, go.transform.position.z);
                        if ((op - c).sqrMagnitude > r2) continue;
                        if (durationA <= 0f) ctrl.AddPermanentDeathBuff(sourceId, 0f, addAtk);
                        else ctrl.AddTimedAttackBuff(addAtk, durationA);
                        applied++;
                    }
                    Debug.Log($"[DeathEffect/Fallback BuffAlliesAttack] applied={applied}");
                }
                break;
            case DeathEffectType.BuffAlliesSpeed:
                if (data.deathEffectCircle > 0f && data.deathSpeed > 0f)
                {
                    var all = GameObject.FindGameObjectsWithTag("Monster");
                    Vector2 c = Pos2();
                    float r2 = data.deathEffectCircle * data.deathEffectCircle;
                    int applied = 0;
                    float addSpd = Mathf.Max(0f, data.deathSpeed);
                    float durationS = data.deathBuffSpeedDuration;
                    int sourceId = gameObject.GetInstanceID();
                    foreach (var go in all)
                    {
                        if (go == gameObject) continue;
                        var ctrl = go.GetComponent<MonsterController>();
                        var hp = go.GetComponentInChildren<MonsterHealth>();
                        if (ctrl == null || hp == null || hp.IsDead) continue;
                        Vector2 op = new Vector2(go.transform.position.x, go.transform.position.z);
                        if ((op - c).sqrMagnitude > r2) continue;
                        if (durationS <= 0f) ctrl.AddPermanentDeathBuff(sourceId, addSpd, 0);
                        else ctrl.AddTimedSpeedBuff(addSpd, durationS);
                        applied++;
                    }
                    Debug.Log($"[DeathEffect/Fallback BuffAlliesSpeed] applied={applied}");
                }
                break;
            case DeathEffectType.SlowEnemies:
                if (data.deathEffectCircle > 0f && data.deathSlowMultiplier < 1f)
                {
                    Collider[] hits = Physics.OverlapSphere(transform.position, data.deathEffectCircle);
                    int slowed = 0;
                    foreach (var col in hits)
                    {
                        var adv = col.GetComponent<AdventurerController>();
                        if (adv != null) { adv.ApplyMoveSpeedDebuff(Mathf.Clamp(data.deathSlowMultiplier, 0f, 1f), data.deathSlowDuration); slowed++; }
                    }
                    Debug.Log($"[DeathEffect/Fallback SlowEnemies] slowed={slowed}");
                }
                break;
            case DeathEffectType.PoisonSwamp:
                if (data.deathPoisonSwampPrefab != null)
                {
                    var obj = Instantiate(
                        data.deathPoisonSwampPrefab,
                        transform.position,                  // 死んだ位置
                        Quaternion.Euler(90f, 0f, 0f)       // X+90
                    );
                    var swamp = obj.GetComponent<PoisonSwamp>();
                    if (swamp != null)
                    {
                        swamp.lifeTime = data.deathPoisonSwampDuration;
                        swamp.damagePerTick = data.deathPoisonDamagePerTick;
                        swamp.tickInterval = data.deathPoisonTickInterval;
                    }
                    Debug.Log("[DeathEffect/Fallback PoisonSwamp] spawned (at death position, RotX+90)");
                }
                break;
            case DeathEffectType.PermanentBuffLegacy:
                if (data.deathEffectCircle > 0f && (data.deathSpeed > 0f || data.deathAttack > 0f))
                {
                    Vector2 c = Pos2();
                    float r2 = data.deathEffectCircle * data.deathEffectCircle;
                    var all = GameObject.FindGameObjectsWithTag("Monster");
                    int sourceId = gameObject.GetInstanceID();
                    int applied = 0;
                    int addAtkLegacy = Mathf.Max(0, Mathf.RoundToInt(data.deathAttack)); // 修正: float→int
                    float addSpdLegacy = Mathf.Max(0f, data.deathSpeed);
                    foreach (var go in all)
                    {
                        if (go == gameObject) continue;
                        var ctrl = go.GetComponent<MonsterController>();
                        var hp = go.GetComponentInChildren<MonsterHealth>();
                        if (ctrl == null || hp == null || hp.IsDead) continue;
                        Vector2 op = new Vector2(go.transform.position.x, go.transform.position.z);
                        if ((op - c).sqrMagnitude > r2) continue;
                        ctrl.AddPermanentDeathBuff(sourceId, addSpdLegacy, addAtkLegacy);
                        applied++;
                    }
                    Debug.Log($"[DeathEffect/Fallback PermanentBuffLegacy] applied={applied}");
                }
                break;
        }
    }

    /// <summary>
    /// 死亡時効果の要約をログ出力します（種類、半径、速度／攻撃バフ、爆発、回復、スロー、毒沼など）。
    /// </summary>
    private void LogDeathEffectSummary()
    {
        if (monsterData == null)
        {
            Debug.Log("[MonsterDeath] monsterData が null のため要約不可");
            return;
        }
        var type = monsterData.deathEffectType;
        if (type == DeathEffectType.None)
        {
            Debug.Log($"[MonsterDeath] {monsterName} 死亡: DeathEffectType=None");
            return;
        }
        var msg = new StringBuilder();
        msg.Append($"[MonsterDeath] {monsterName} 死亡効果発動: Type={type}");
        if (monsterData.deathEffectCircle > 0f) msg.Append($", Radius={monsterData.deathEffectCircle:F2}");
        if (monsterData.deathSpeed > 0f)
        {
            msg.Append($", Speed+{monsterData.deathSpeed:F2}");
            msg.Append(monsterData.deathBuffSpeedDuration > 0f ? $"({monsterData.deathBuffSpeedDuration:F2}s)" : "(perm)");
        }
        int deathAtkInt = Mathf.RoundToInt(monsterData.deathAttack);
        if (deathAtkInt > 0)
        {
            msg.Append($", Atk+{deathAtkInt}");
            msg.Append(monsterData.deathBuffAttackDuration > 0f ? $"({monsterData.deathBuffAttackDuration:F2}s)" : "(perm)");
        }
        if (monsterData.deathExplosionDamage > 0) msg.Append($", ExplosionDamage={monsterData.deathExplosionDamage}");
        if (monsterData.deathHealAmount > 0) msg.Append($", AllyHeal={monsterData.deathHealAmount}");
        if (monsterData.deathSlowMultiplier < 1f)
        {
            msg.Append($", Slow×{monsterData.deathSlowMultiplier:F2}");
            msg.Append(monsterData.deathSlowDuration > 0f ? $"({monsterData.deathSlowDuration:F2}s)" : "(perm)");
        }
        if (monsterData.deathPoisonSwampPrefab != null)
        {
            msg.Append($", PoisonSwamp dmg/tick={monsterData.deathPoisonDamagePerTick}");
            msg.Append($", tickInterval={monsterData.deathPoisonTickInterval:F2}s");
            msg.Append(monsterData.deathPoisonSwampDuration > 0f ? $", duration={monsterData.deathPoisonSwampDuration:F2}s" : ", duration=perm");
        }
        Debug.Log(msg.ToString());
    }

    /// <summary>
    /// 永続死亡バフ（速度／攻撃）を追加します。ソースIDで二重適用を防止します。
    /// </summary>
    /// <param name="sourceId">付与元識別ID。</param>
    /// <param name="addSpeed">加算する速度。</param>
    /// <param name="addAttack">加算する攻撃力。</param>
    public void AddPermanentDeathBuff(int sourceId, float addSpeed, int addAttack)
    {
        if (_deathBuffSources == null) _deathBuffSources = new HashSet<int>();
        if (_deathBuffSources.Contains(sourceId)) return;
        _deathBuffSources.Add(sourceId);
        _permSpeedBonus += Mathf.Max(0f, addSpeed);
        _permAttackBonus += Mathf.Max(0, addAttack);
        RecomputeRuntimeStatsImmediate();
    }

    /// <summary>
    /// 一時攻撃力バフを付与します。duration が 0 以下の場合は永続として扱います。
    /// </summary>
    /// <param name="addAttack">加算攻撃力。</param>
    /// <param name="duration">持続時間（秒）。</param>
    public void AddTimedAttackBuff(int addAttack, float duration)
    {
        int add = Mathf.Max(0, addAttack);
        if (add == 0) return;
        if (duration <= 0f)
        {
            AddPermanentDeathBuff(gameObject.GetInstanceID() ^ addAttack.GetHashCode(), 0f, add);
            return;
        }
        StartCoroutine(AttackBuffRoutine(add, duration));
    }

    /// <summary>
    /// 攻撃力バフのコルーチン。開始時に加算し、経過後に減算して元に戻します。
    /// </summary>
    /// <param name="addAttack">加算攻撃力。</param>
    /// <param name="duration">持続時間（秒）。</param>
    private IEnumerator AttackBuffRoutine(int addAttack, float duration)
    {
        _tempAttackBonus += addAttack;
        RecomputeRuntimeStatsImmediate();
        yield return new WaitForSeconds(duration);
        _tempAttackBonus -= addAttack;
        RecomputeRuntimeStatsImmediate();
    }

    /// <summary>
    /// 一時速度バフを付与します。duration が 0 以下の場合は永続として扱います。
    /// </summary>
    /// <param name="addSpeed">加算速度。</param>
    /// <param name="duration">持続時間（秒）。</param>
    public void AddTimedSpeedBuff(float addSpeed, float duration)
    {
        float add = Mathf.Max(0f, addSpeed);
        if (add <= 0f) return;
        if (duration <= 0f)
        {
            AddPermanentDeathBuff(gameObject.GetInstanceID() ^ addSpeed.GetHashCode(), add, 0);
            return;
        }
        StartCoroutine(SpeedBuffRoutine(add, duration));
    }

    /// <summary>
    /// 速度バフのコルーチン。開始時に加算し、経過後に減算して元に戻します。
    /// </summary>
    /// <param name="addSpeed">加算速度。</param>
    /// <param name="duration">持続時間（秒）。</param>
    private IEnumerator SpeedBuffRoutine(float addSpeed, float duration)
    {
        _tempSpeedBonus += addSpeed;
        RecomputeRuntimeStatsImmediate();
        yield return new WaitForSeconds(duration);
        _tempSpeedBonus -= addSpeed;
        RecomputeRuntimeStatsImmediate();
    }

    /// <summary>
    /// 近接ヒットタイミングで呼ばれるイベント。ダメージ適用と対象エフェクト再生を行います。
    /// </summary>
    public void OnAttackHit()
    {
        Debug.Log($"{DebugTag} OnAttackHit enter: target={(target ? target.name : "null")}");

        if (target == null || monsterData == null) return;

        // ダメージ適用
        var sink = FindDamageSinkFor(target);
        if (sink != null)
        {
            sink.Invoke(CurrentAttackPower);
            Debug.Log($"{DebugTag} Damage applied: {CurrentAttackPower}");
        }

        var def = UseRangedEffects || Muzzle != null ? RangedEffect : MeleeEffect;
        Debug.Log($"{DebugTag} Play target effect: def={(def ? def.name : "null")}");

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

    /// <summary>
    /// 射撃イベント。アニメータのトリガー送信のフォールバック、PlaneAttack 実行、射出体生成／到達時エフェクト再生等を行います。
    /// </summary>
    public void OnAttackShoot()
    {
        Debug.Log($"{DebugTag} OnAttackShoot enter: target={(target ? target.name : "null")}, useRanged={UseRangedEffects}, muzzle={(Muzzle ? Muzzle.name : "null")}, rangedEff={(RangedEffect ? RangedEffect.name : "null")}");

        if (animator != null)
        {
            string trig = (UseRangedEffects || Muzzle != null) ? rangedTriggerName : meleeTriggerName;
            if (!string.IsNullOrEmpty(trig))
            {
                animator.SetTrigger(trig);
                Debug.Log($"{DebugTag} Animator trigger (fallback) sent: {trig}");
            }
        }

        if (attackState == null || monsterData == null) { Debug.Log($"{DebugTag} OnAttackShoot aborted: attackState/monsterData null"); return; }

        attackState.PlaneAttack(this, CurrentAttackPower);
        Debug.Log($"{DebugTag} PlaneAttack invoked");

        if ((UseRangedEffects || Muzzle != null) && RangedEffect != null && target != null)
        {
            Vector3 startPos = (Muzzle != null) ? Muzzle.position : transform.TransformPoint(monsterData.planeLocalSpawnOffset);

            Vector3 targetPosXZ = new Vector3(target.position.x, startPos.y, target.position.z);
            float desiredDuration = 0.5f;
            float dist = Vector3.Distance(startPos, targetPosXZ);
            float speed = (dist > 1e-6f) ? (dist / Mathf.Max(0.01f, desiredDuration)) : monsterData.planeSpeed;

            float maxLife = Mathf.Max(desiredDuration + 0.1f, monsterData.planeMaxLifetime);
            float arc = 0f;

            System.Action onArrived = () =>
            {
                var def = RangedEffect;
                Debug.Log($"{DebugTag} Projectile arrived: play target effect def={(def ? def.name : "null")}");

                if (def != null)
                {
                    var ctx = new AttackEffectContext
                    {
                        attacker = transform,
                        target = target,
                        kind = AttackVisualKind.Ranged,
                        attackerMuzzle = Muzzle
                    };
                    EffectPlaybackService.Instance.PlayAttackEffect(def, ctx);
                }
            };

            Debug.Log($"{DebugTag} Spawn projectile: start={startPos}, targetXZ={targetPosXZ}, dist={dist:F2}, speed={speed:F2}");
            SimpleProjectile.Spawn(
                RangedEffect.selfEffectPrefab,
                startPos,
                target,
                speed,
                maxLife,
                arc,
                onArrived
            );
        }
        else
        {
            Debug.Log($"{DebugTag} Skip projectile: cond={(UseRangedEffects || Muzzle != null)}, rangedEff={(RangedEffect ? RangedEffect.name : "null")}, target={(target ? target.name : "null")}");
        }
    }

    /// <summary>
    /// 指定トランスフォームから適切なダメージ適用先（IDamageable 等）を探索し、適用アクションを返します。
    /// </summary>
    /// <param name="t">探索対象トランスフォーム。</param>
    /// <returns>ダメージ適用アクション。見つからない場合は null。</returns>
    private System.Action<int> FindDamageSinkFor(Transform t)
    {
        if (t == null) return null;

        var d = t.GetComponentInParent<IDamageable>();
        if (d == null) d = t.GetComponent<IDamageable>();
        if (d == null) d = t.GetComponentInChildren<IDamageable>();
        if (d != null) return amt => d.TakeDamage(amt);

        var ah = t.GetComponentInParent<AdventurerHealth>();
        if (ah == null) ah = t.GetComponent<AdventurerHealth>();
        if (ah == null) ah = t.GetComponentInChildren<AdventurerHealth>();
        if (ah != null) return amt => ah.TakeDamage(amt);

        var mh = t.GetComponentInParent<MonsterHealth>();
        if (mh == null) mh = t.GetComponent<MonsterHealth>();
        if (mh == null) mh = t.GetComponentInChildren<MonsterHealth>();
        if (mh != null) return amt => mh.TakeDamage(amt);

        return null;
    }


}
