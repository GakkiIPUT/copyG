using UnityEngine;
using UnityEngine.AI;

public class MonsterChaseState : MonsterBaseState
{
    private MonsterData cachedData;

    [SerializeField] private float repathInterval = 0.25f;
    private float repathTimer = 0f;

    [SerializeField] private float stabilizeCheckInterval = 0.08f;
    [SerializeField] private float maxWarmupSeconds = 0.06f;
    private float warmupTimer = 0f;

    public override void Execute(MonsterController monster)
    {
        if (cachedData == null)
        {
            cachedData = monster.GetMyData();
            if (cachedData == null)
            {
                Debug.LogWarning("[ChaseState] モンスターデータが取得できません");
                return;
            }
        }

        if (monster.target == null)
        {
            if (monster.agent != null && monster.agent.enabled)
            {
                monster.agent.isStopped = true;
                monster.agent.ResetPath();
            }
            monster.ReturnToPatrol();
            return;
        }

        var agent = monster.agent;
        if (agent == null)
        {
            Vector2 my2 = monster.Pos2();
            Vector2 to2 = MonsterController.Dir2(my2, monster.TargetPos2());
            monster.SetPos2(my2 + to2 * monster.CurrentMoveSpeed * Time.deltaTime);
            return;
        }

        if (!agent.enabled)
        {
            Vector3 keep = monster.transform.position;

            agent.updateRotation = false;
            agent.angularSpeed = 0f;
            agent.baseOffset = 0f;
            agent.speed = monster.CurrentMoveSpeed;
            agent.acceleration = 100f;
            agent.autoBraking = true;
            //agent.stoppingDistance = cachedData.attackRange;
            agent.stoppingDistance = Mathf.Sqrt(cachedData.attackRange) * 0.85f;

            agent.updatePosition = false;
            agent.nextPosition = keep;
            agent.enabled = true;

            warmupTimer = 0f;
            repathTimer = 0f;
        }

        warmupTimer += Time.deltaTime;
        if (warmupTimer < maxWarmupSeconds)
        {
            agent.speed = monster.CurrentMoveSpeed;
            agent.updatePosition = false;
            agent.nextPosition = monster.transform.position;
        }

        Vector3 dst = monster.target.position;

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f)
        {
            agent.speed = monster.CurrentMoveSpeed;
            agent.SetDestination(dst);
            repathTimer = repathInterval;
        }

        if (agent.pathStatus == NavMeshPathStatus.PathInvalid)
        {
            Vector2 my2 = monster.Pos2();
            Vector2 to2 = MonsterController.Dir2(my2, monster.TargetPos2());
            monster.SetPos2(my2 + to2 * monster.CurrentMoveSpeed * Time.deltaTime);
            return;
        }

        Vector3 next = agent.nextPosition;
        Vector3 flatNext = new Vector3(next.x, monster.transform.position.y, next.z);

        monster.transform.position = Vector3.MoveTowards(
            monster.transform.position,
            flatNext,
            monster.CurrentMoveSpeed * Time.deltaTime
        );

        agent.nextPosition = monster.transform.position;
    }
}


//using UnityEngine;
//using UnityEngine.AI;

//public class MonsterChaseState : MonsterBaseState
//{
//    private MonsterData cachedData;

//    // 目的地の再設定間隔
//    [SerializeField] private float repathInterval = 0.25f;
//    private float repathTimer = 0f;

//    // === 初期 enable 直後の安定化（座標スナップ対策） ===
//    [SerializeField] private float stablePosEpsilon = 1f;    // 位置許容差[m]
//    [SerializeField] private bool requirePathReady = true;   // pathPending==false を待つか
//    [SerializeField] private bool useTimeoutFallback = true; // タイムアウトで強制移行するか
//    [SerializeField] private float maxWarmupSeconds = 0.06f;

//    private bool stabilizing = false;
//    private float stabilizeStartTime = 0f;

//    // === 追跡アルゴリズムを名前で切替 ===
//    private System.Action<MonsterController, MonsterData, NavMeshAgent> chaseImpl;
//    private bool chaseImplInitialized = false;

//    // === 遠回り（Detour）設定 ===
//    [Header("Detour (遠回り追跡)")]
//    [SerializeField] private bool useDetourChase = true;   // 「HP」などで使う
//    [SerializeField] private float detourBehindOffset = 1.5f;

//    public override void Execute(MonsterController monster)
//    {
//        if (cachedData == null)
//        {
//            cachedData = monster.GetMyData();
//            if (cachedData == null) return;
//        }

//        // Agent を取得 or 確保
//        var agent = monster.agent != null ? monster.agent : monster.GetComponent<NavMeshAgent>();
//        if (agent == null)
//        {
//            Debug.LogError("[ChaseState] NavMeshAgent が見つかりません。プレハブに追加し、通常は enabled=false にしてください。");
//            return;
//        }
//        monster.agent = agent;

//        // Agent 初期 enable と安定化セットアップ（Transform を動かさない）
//        if (!agent.enabled)
//        {
//            Vector3 keep = monster.transform.position;

//            agent.updateRotation = false;
//            agent.angularSpeed = 0f;
//            agent.baseOffset = 0f;

//            // ★ 実効移動速度に統一
//            agent.speed = monster.CurrentMoveSpeed;
//            agent.acceleration = 100f;
//            agent.autoBraking = true;
//            agent.stoppingDistance = cachedData.attackRange;

//            // Transform を動かさない（内部だけ動かす）→安定したら true に戻す
//            agent.updatePosition = false;
//            agent.nextPosition = keep;
//            agent.enabled = true;

//            // 念のため Transform を保持
//            monster.transform.position = keep;

//            // 安定化フェーズ開始
//            stabilizing = true;
//            stabilizeStartTime = Time.time;
//        }
//        else
//        {
//            // 既に enable 済みでも速度が変わっている可能性に備えて同期
//            agent.speed = monster.CurrentMoveSpeed;
//        }

//        // 初回だけ：monsterName で追跡関数を選ぶ
//        if (!chaseImplInitialized)
//        {
//            switch (monster.monsterName)
//            {
//                case "Base":
//                    // ベースは Detour のデモ
//                    chaseImpl = ChaseDetour;
//                    break;

//                case "HP":
//                    // HP は素直に最短追跡に
//                    chaseImpl = ChaseShortest;
//                    break;

//                default:
//                    chaseImpl = ChaseShortest;
//                    break;
//            }
//            chaseImplInitialized = true;
//        }

//        // === enable 直後の安定化 ===
//        if (stabilizing)
//        {
//            // 毎フレーム：内部位置を Transform に押し戻す
//            agent.nextPosition = monster.transform.position;

//            float eps2 = stablePosEpsilon * stablePosEpsilon;
//            bool posOk = (agent.nextPosition - monster.transform.position).sqrMagnitude < eps2;
//            bool onMesh = agent.isOnNavMesh;
//            bool pathOk = !requirePathReady || !agent.pathPending;

//            // 条件が揃えば、Transform 更新を Agent に任せる
//            if ((onMesh && posOk && pathOk) ||
//                (useTimeoutFallback && (Time.time - stabilizeStartTime) > maxWarmupSeconds))
//            {
//                agent.nextPosition = monster.transform.position; // 念押し
//                agent.updatePosition = true;
//                stabilizing = false;
//            }
//            else
//            {
//                return; // まだ安定していない → 今フレームは Transform を保持したまま抜ける
//            }
//        }

//        // 以降は通常運転
//        if (monster.target == null) return;

//        // 追跡アルゴリズム実行
//        chaseImpl?.Invoke(monster, cachedData, agent);
//    }

//    // =========================
//    //  追跡アルゴリズム
//    // =========================

//    /// <summary>最短型：ターゲットへ普通に追跡</summary>
//    private void ChaseShortest(MonsterController m, MonsterData d, NavMeshAgent agent)
//    {
//        repathTimer += Time.deltaTime;
//        if (repathTimer < repathInterval) return;
//        repathTimer = 0f;

//        Vector3 dst = new Vector3(
//            m.target.position.x,
//            m.transform.position.y, // FixedYを使わず現在のYを維持
//            m.target.position.z
//        );

//        agent.speed = m.CurrentMoveSpeed; // 念のため毎回同期
//        agent.SetDestination(dst);
//    }

//    /// <summary>簡易 Detour：ターゲット背後を狙う目的地を置く</summary>
//    private void ChaseDetour(MonsterController m, MonsterData d, NavMeshAgent agent)
//    {
//        repathTimer += Time.deltaTime;
//        if (repathTimer < repathInterval) return;
//        repathTimer = 0f;

//        // Detour 無効指定なら最短にフォールバック
//        if (!useDetourChase || m.target == null)
//        {
//            ChaseShortest(m, d, agent);
//            return;
//        }

//        Vector3 toM = (m.transform.position - m.target.position);
//        Vector3 behind = m.target.position + toM.normalized * detourBehindOffset;
//        Vector3 dst = new Vector3(behind.x, m.transform.position.y, behind.z);

//        agent.speed = m.CurrentMoveSpeed; // 念のため同期
//        agent.SetDestination(dst);
//    }
//}


////using UnityEngine;
////using UnityEngine.AI;

////public class MonsterChaseState : MonsterBaseState
////{
////    private MonsterData cachedData;

////    // 経路の再設定間隔
////    [SerializeField] private float repathInterval = 0.25f;
////    private float repathTimer = 0f;

////    // enable直後の安定化
////    [SerializeField] private float stablePosEpsilon = 1f;
////    [SerializeField] private bool requirePathReady = true;

////    // 追跡アルゴリズム切替
////    private System.Action<MonsterController, MonsterData, NavMeshAgent> chaseImpl;
////    private bool chaseImplInitialized = false;

////    // Detour 追跡（簡易）
////    [Header("Detour (遠回り追跡)")]
////    [SerializeField] private bool useDetourChase = true;
////    [SerializeField] private float detourBehindOffset = 1.5f;

////    public override void Execute(MonsterController monster)
////    {
////        if (cachedData == null)
////        {
////            cachedData = monster.GetMyData();
////            if (cachedData == null) return;
////        }

////        // Agent 確保
////        var agent = monster.agent != null ? monster.agent : monster.GetComponent<NavMeshAgent>();
////        if (agent == null)
////        {
////            Debug.LogError("[ChaseState] NavMeshAgent が見つかりません。プレハブに追加し、通常は enabled=false にしてください。");
////            return;
////        }
////        monster.agent = agent;

////        // 初期 enable ＆実効速度同期
////        if (!agent.enabled)
////        {
////            Vector3 keep = monster.transform.position;

////            agent.updateRotation = false;
////            agent.angularSpeed = 0f;
////            agent.baseOffset = 0f;

////            // ★ 実効移動速度を反映
////            agent.speed = monster.CurrentMoveSpeed;
////            agent.acceleration = 100f;
////            agent.autoBraking = true;
////            agent.stoppingDistance = cachedData.attackRange;

////            agent.updatePosition = false;
////            agent.nextPosition = keep;
////            agent.enabled = true;
////            monster.transform.position = keep;
////        }
////        else
////        {
////            // 既に enable 済みでも速度が変わっている可能性に備えて同期
////            agent.speed = monster.CurrentMoveSpeed;
////        }

////        // 初回だけ実装選択
////        if (!chaseImplInitialized)
////        {
////            switch (monster.monsterName)
////            {
////                case "Base":
////                    chaseImpl = ChaseDetour; // デモとして Detour
////                    break;
////                case "HP":
////                    //chaseImpl = ChaseDetour;
////                    chaseImpl = ChaseShortest;
////                    break;
////                default:
////                    chaseImpl = ChaseShortest;
////                    break;
////            }
////            chaseImplInitialized = true;
////        }

////        // ターゲットがなければ終了
////        if (monster.target == null) return;

////        // 実装
////        chaseImpl(monster, cachedData, agent);
////    }

////    // --- 最短追跡 ---
////    private void ChaseShortest(MonsterController m, MonsterData d, NavMeshAgent agent)
////    {
////        repathTimer += Time.deltaTime;
////        if (repathTimer < repathInterval) return;
////        repathTimer = 0f;

////        Vector3 dst = new Vector3(m.target.position.x, m.transform.position.y, m.target.position.z);
////        agent.SetDestination(dst);

////        // Transform へ投影
////        agent.nextPosition = m.transform.position;
////        agent.updatePosition = true;
////        m.transform.position = agent.nextPosition;
////    }

////    // --- ターゲット背後を狙う簡易Detour ---
////    private void ChaseDetour(MonsterController m, MonsterData d, NavMeshAgent agent)
////    {
////        repathTimer += Time.deltaTime;
////        if (repathTimer < repathInterval) return;
////        repathTimer = 0f;

////        Vector3 toM = (m.transform.position - m.target.position);
////        Vector3 behind = m.target.position + toM.normalized * detourBehindOffset;
////        Vector3 dst = new Vector3(behind.x, m.transform.position.y, behind.z);

////        agent.speed = m.CurrentMoveSpeed; // 念のため同期
////        agent.SetDestination(dst);

////        agent.nextPosition = m.transform.position;
////        agent.updatePosition = true;
////        m.transform.position = agent.nextPosition;
////    }
////}


//////using UnityEngine;
//////using UnityEngine.AI;

//////public class MonsterChaseState : MonsterBaseState
//////{
//////    private MonsterData cachedData;

//////    // 目的地の再設定間隔
//////    [SerializeField] private float repathInterval = 0.25f;
//////    private float repathTimer = 0f;

//////    // === 初期 enable 直後の安定化（座標スナップ対策） ===
//////    [SerializeField] private float stablePosEpsilon = 1f;    // 位置許容差[m]
//////    [SerializeField] private bool requirePathReady = true;   // pathPending==false を待つか
//////    [SerializeField] private bool useTimeoutFallback = false;
//////    [SerializeField] private float maxWarmupSeconds = 0.05f;

//////    private bool stabilizing = false;
//////    private float stabilizeStartTime = 0f;
//////    private bool destinationPrimed = false;

//////    // === 追跡アルゴリズムを名前で切替 ===
//////    private System.Action<MonsterController, MonsterData, NavMeshAgent> chaseImpl;
//////    private bool chaseImplInitialized = false;

//////    // === 遠回り（Detour）設定 ===
//////    [Header("Detour (遠回り追跡)")]
//////    [SerializeField] private bool useDetourChase = true;   // 「HP」などで使う
//////    [SerializeField] private float detourRadius = 4f;
//////    [SerializeField] private float detourRadiusMax = 10f;
//////    [SerializeField] private float detourRadiusStep = 2f;
//////    [SerializeField] private float detourAngleStep = 30f;
//////    [SerializeField] private float detourReachDist = 0.6f;
//////    [SerializeField] private float detourGainThreshold = 1.15f;  // 最短より何％長ければ遠回り扱い
//////    [SerializeField] private bool preferBehindTarget = true;

//////    private bool inDetour = false;
//////    private Vector3 detourPoint;

//////    public override void Execute(MonsterController monster)
//////    {
//////        if (cachedData == null)
//////        {
//////            cachedData = monster.GetMyData();
//////            if (cachedData == null) return;
//////        }

//////        // Agent を取得 or 確保
//////        var agent = monster.agent != null ? monster.agent : monster.GetComponent<NavMeshAgent>();
//////        if (agent == null)
//////        {
//////            Debug.LogError("[ChaseState] NavMeshAgent が見つかりません。プレハブに追加し、通常は enabled=false にしてください。");
//////            return;
//////        }
//////        monster.agent = agent;

//////        // Agent 初期 enable と安定化セットアップ（Transform を動かさない）
//////        if (!agent.enabled)
//////        {
//////            Vector3 keep = monster.transform.position;

//////            agent.updateRotation = false;
//////            agent.angularSpeed = 0f;
//////            agent.baseOffset = 0f;

//////            // ★ 実効移動速度を反映
//////            agent.speed = monster.CurrentMoveSpeed;
//////            agent.acceleration = 100f;
//////            agent.autoBraking = true;
//////            agent.stoppingDistance = cachedData.attackRange;

//////            agent.updatePosition = false;
//////            agent.nextPosition = keep;
//////            agent.enabled = true;
//////            monster.transform.position = keep;

//////            stabilizing = true;
//////            stabilizeStartTime = Time.time;
//////            destinationPrimed = false;

//////            inDetour = false;
//////        }
//////        else
//////        {
//////            // 既に enable 済みでも速度が変わっている可能性に備えて同期
//////            agent.speed = monster.CurrentMoveSpeed;
//////        }

//////        // 初回だけ：monsterName で追跡関数を選ぶ
//////        if (!chaseImplInitialized)
//////        {
//////            switch (monster.monsterName)
//////            {
//////                case "Base":
//////                    //chaseImpl = ChaseShortest;
//////                    chaseImpl = ChaseDetour;
//////                    break;

//////                case "HP":
//////                    chaseImpl = ChaseDetour;
//////                    break;

//////                default:
//////                    chaseImpl = ChaseShortest;
//////                    break;
//////            }
//////            chaseImplInitialized = true;
//////        }

//////        // === enable 直後の安定化 ===
//////        if (stabilizing)
//////        {
//////            agent.nextPosition = monster.transform.position;

//////            float eps2 = stablePosEpsilon * stablePosEpsilon;
//////            bool posOk = (agent.nextPosition - monster.transform.position).sqrMagnitude < eps2;
//////            bool onMesh = agent.isOnNavMesh;
//////            bool pathOk = !requirePathReady || !agent.pathPending;

//////            Debug.Log($"[Chase/Stabilize] onMesh={onMesh}, posOk={posOk}, pathOk={pathOk}, " +
//////                      $"Δ={(agent.nextPosition - monster.transform.position).magnitude:F3}");

//////            if (onMesh && posOk && pathOk)
//////            {
//////                agent.nextPosition = monster.transform.position;
//////                agent.updatePosition = true;
//////                stabilizing = false;
//////                Debug.Log("[Chase/Stabilize] 条件クリア → updatePosition=true");
//////            }
//////            else
//////            {
//////                if (useTimeoutFallback && (Time.time - stabilizeStartTime) > maxWarmupSeconds)
//////                {
//////                    agent.nextPosition = monster.transform.position;
//////                    agent.updatePosition = true;
//////                    stabilizing = false;
//////                }
//////                else
//////                {
//////                    return;
//////                }
//////            }
//////        }

//////        // 以降は通常運転
//////        if (monster.target == null) return;

//////        // monsterName で選んだ追跡関数を実行
//////        chaseImpl?.Invoke(monster, cachedData, agent);
//////    }

//////    // =========================
//////    //  追跡アルゴリズムたち
//////    // =========================

//////    /// <summary>最短型：ターゲットへ普通に追跡</summary>
//////    private void ChaseShortest(MonsterController monster, MonsterData data, NavMeshAgent agent)
//////    {
//////        repathTimer += Time.deltaTime;
//////        if (repathTimer >= repathInterval)
//////        {
//////            Vector3 dst = new Vector3(
//////                monster.target.position.x,
//////                monster.FixedY,
//////                monster.target.position.z
//////            );
//////            agent.SetDestination(dst);
//////            repathTimer = 0f;
//////        }
//////    }

//////    /// <summary>遠回り型：中継点→ターゲットの二段構えで回り込む</summary>
//////    private void ChaseDetour(MonsterController monster, MonsterData data, NavMeshAgent agent)
//////    {
//////        // 中継点到達チェック
//////        if (inDetour)
//////        {
//////            Vector3 flat = new Vector3(
//////                monster.transform.position.x - detourPoint.x,
//////                0f,
//////                monster.transform.position.z - detourPoint.z
//////            );
//////            if (flat.sqrMagnitude <= detourReachDist * detourReachDist)
//////            {
//////                inDetour = false; // 中継点フェーズ終了
//////            }
//////        }

//////        repathTimer += Time.deltaTime;
//////        if (repathTimer < repathInterval) return;
//////        repathTimer = 0f;

//////        if (!useDetourChase)
//////        {
//////            ChaseShortest(monster, data, agent);
//////            return;
//////        }

//////        if (!inDetour)
//////        {
//////            if (TryPlanDetour(monster, agent, monster.target, out detourPoint))
//////            {
//////                agent.SetDestination(new Vector3(detourPoint.x, monster.FixedY, detourPoint.z));
//////                inDetour = true;
//////            }
//////            else
//////            {
//////                // 意味のある遠回りが作れなければ最短
//////                Vector3 dst = new Vector3(
//////                    monster.target.position.x,
//////                    monster.FixedY,
//////                    monster.target.position.z
//////                );
//////                agent.SetDestination(dst);
//////            }
//////        }
//////        else
//////        {
//////            // いまは中継点フェーズ
//////            Vector3 mid = new Vector3(detourPoint.x, monster.FixedY, detourPoint.z);
//////            agent.SetDestination(mid);
//////        }
//////    }

//////    // =========================
//////    //  補助関数
//////    // =========================

//////    /// <summary>NavMesh 経路長。失敗時は負値。</summary>
//////    private float ComputePathLength(NavMeshAgent agent, Vector3 start, Vector3 end)
//////    {
//////        var path = new NavMeshPath();
//////        if (!NavMesh.CalculatePath(start, end, NavMesh.AllAreas, path)) return -1f;
//////        if (path.status != NavMeshPathStatus.PathComplete) return -1f;

//////        float len = 0f;
//////        var c = path.corners;
//////        for (int i = 1; i < c.Length; i++)
//////        {
//////            Vector3 a = c[i - 1]; a.y = 0f;
//////            Vector3 b = c[i]; b.y = 0f;
//////            len += Vector3.Distance(a, b);
//////        }
//////        return len;
//////    }

//////    /// <summary>
//////    /// ターゲット周囲から「最短より十分に長い総距離」になる中継点を探索。
//////    /// 見つかれば outPoint を返す。
//////    /// 総距離 = (現在→中継) + (中継→ターゲット)
//////    /// </summary>
//////    private bool TryPlanDetour(MonsterController monster, NavMeshAgent agent, Transform target, out Vector3 outPoint)
//////    {
//////        outPoint = Vector3.zero;

//////        float directLen = ComputePathLength(agent, monster.transform.position, target.position);
//////        if (directLen <= 0f || float.IsInfinity(directLen)) return false;

//////        // 背面優先：ターゲット→モンスター方向を基準角に
//////        Vector3 t2m = monster.transform.position - target.position;
//////        t2m.y = 0f;
//////        if (t2m.sqrMagnitude < 1e-4f) t2m = new Vector3(1, 0, 0);
//////        float baseAngle = preferBehindTarget ? Mathf.Atan2(t2m.z, t2m.x) * Mathf.Rad2Deg : 0f;

//////        float bestLen = -1f;
//////        Vector3 bestPt = Vector3.zero;

//////        for (float r = detourRadius; r <= detourRadiusMax + 1e-3f; r += detourRadiusStep)
//////        {
//////            for (float a = 0f; a <= 180f + 1e-3f; a += detourAngleStep)
//////            {
//////                foreach (int sign in new int[] { +1, -1 })
//////                {
//////                    float deg = baseAngle + sign * a;
//////                    float rad = deg * Mathf.Deg2Rad;

//////                    Vector3 cand = new Vector3(
//////                        target.position.x + Mathf.Cos(rad) * r,
//////                        monster.FixedY,
//////                        target.position.z + Mathf.Sin(rad) * r
//////                    );

//////                    if (!NavMesh.SamplePosition(cand, out var hit, 1.5f, NavMesh.AllAreas))
//////                        continue;

//////                    float len1 = ComputePathLength(agent, monster.transform.position, hit.position);
//////                    if (len1 <= 0f) continue;
//////                    float len2 = ComputePathLength(agent, hit.position, target.position);
//////                    if (len2 <= 0f) continue;

//////                    float total = len1 + len2;

//////                    if (total >= directLen * detourGainThreshold)
//////                    {
//////                        if (bestLen < 0f || total < bestLen)
//////                        {
//////                            bestLen = total;
//////                            bestPt = hit.position;
//////                        }
//////                    }
//////                }
//////            }
//////        }

//////        if (bestLen > 0f)
//////        {
//////            outPoint = bestPt;
//////            return true;
//////        }
//////        return false;
//////    }
//////}


////////using UnityEngine;
////////using UnityEngine.AI;

////////public class MonsterChaseState : MonsterBaseState
////////{
////////    private MonsterData cachedData;

////////    // 目的地の再設定間隔
////////    [SerializeField] private float repathInterval = 0.25f;
////////    private float repathTimer = 0f;

////////    // === 初期 enable 直後の安定化（座標スナップ対策） ===
////////    [SerializeField] private float stablePosEpsilon = 1f;    // 位置許容差[m]
////////    [SerializeField] private bool requirePathReady = true; // pathPending==false を待つか
////////    [SerializeField] private bool useTimeoutFallback = false;
////////    [SerializeField] private float maxWarmupSeconds = 0.05f;

////////    private bool stabilizing = false;
////////    private float stabilizeStartTime = 0f;
////////    private bool destinationPrimed = false;

////////    // === 追跡アルゴリズムを名前で切替 ===
////////    private System.Action<MonsterController, MonsterData, NavMeshAgent> chaseImpl;
////////    private bool chaseImplInitialized = false;

////////    // === 遠回り（Detour）設定 ===
////////    [Header("Detour (遠回り追跡)")]
////////    [SerializeField] private bool useDetourChase = true;   // 「HP」などで使う
////////    [SerializeField] private float detourRadius = 4f;
////////    [SerializeField] private float detourRadiusMax = 10f;
////////    [SerializeField] private float detourRadiusStep = 2f;
////////    [SerializeField] private float detourAngleStep = 30f;
////////    [SerializeField] private float detourReachDist = 0.6f;
////////    [SerializeField] private float detourGainThreshold = 1.15f;  // 最短より何％長ければ遠回り扱い
////////    [SerializeField] private bool preferBehindTarget = true;

////////    private bool inDetour = false;
////////    private Vector3 detourPoint;

////////    public override void Execute(MonsterController monster)
////////    {
////////        if (cachedData == null)
////////        {
////////            cachedData = monster.GetMyData();
////////            if (cachedData == null) return;
////////        }

////////        // Agent を取得 or 確保
////////        var agent = monster.agent != null ? monster.agent : monster.GetComponent<NavMeshAgent>();
////////        if (agent == null)
////////        {
////////            Debug.LogError("[ChaseState] NavMeshAgent が見つかりません。プレハブに追加し、通常は enabled=false にしてください。");
////////            return;
////////        }
////////        monster.agent = agent;

////////        // Agent 初期 enable と安定化セットアップ（Transform を動かさない）
////////        if (!agent.enabled)
////////        {
////////            Vector3 keep = monster.transform.position;

////////            agent.updateRotation = false;
////////            agent.angularSpeed = 0f;
////////            agent.baseOffset = 0f;

////////            agent.speed = cachedData.moveSpeed;
////////            agent.acceleration = 100f;
////////            agent.autoBraking = true;
////////            agent.stoppingDistance = cachedData.attackRange;

////////            agent.updatePosition = false;
////////            agent.nextPosition = keep;
////////            agent.enabled = true;
////////            monster.transform.position = keep;

////////            stabilizing = true;
////////            stabilizeStartTime = Time.time;
////////            destinationPrimed = false;

////////            inDetour = false;
////////        }

////////        // 初回だけ：monsterName で追跡関数を選ぶ
////////        if (!chaseImplInitialized)
////////        {
////////            switch (monster.monsterName)
////////            {
////////                case "Base":
////////                    //chaseImpl = ChaseShortest;
////////                    chaseImpl = ChaseDetour;
////////                    break;

////////                case "HP":
////////                    // 遠回り型（TryPlanDetour を使う）
////////                    //chaseImpl = ChaseDetour;
////////                    break;

////////                default:
////////                    chaseImpl = ChaseShortest;
////////                    break;
////////            }
////////            chaseImplInitialized = true;
////////        }

////////        // === enable 直後の安定化 ===
////////        if (stabilizing)
////////        {
////////            agent.nextPosition = monster.transform.position;

////////            float eps2 = stablePosEpsilon * stablePosEpsilon;
////////            bool posOk = (agent.nextPosition - monster.transform.position).sqrMagnitude < eps2;
////////            bool onMesh = agent.isOnNavMesh;
////////            bool pathOk = !requirePathReady || !agent.pathPending;

////////            Debug.Log($"[Chase/Stabilize] onMesh={onMesh}, posOk={posOk}, pathOk={pathOk}, " +
////////                      $"Δ={(agent.nextPosition - monster.transform.position).magnitude:F3}");

////////            if (onMesh && posOk && pathOk)
////////            {
////////                agent.nextPosition = monster.transform.position;
////////                agent.updatePosition = true;
////////                stabilizing = false;
////////                Debug.Log("[Chase/Stabilize] 条件クリア → updatePosition=true");
////////            }
////////            else
////////            {
////////                if (useTimeoutFallback && (Time.time - stabilizeStartTime) > maxWarmupSeconds)
////////                {
////////                    agent.nextPosition = monster.transform.position;
////////                    agent.updatePosition = true;
////////                    stabilizing = false;
////////                }
////////                else
////////                {
////////                    return;
////////                }
////////            }
////////        }

////////        // 以降は通常運転
////////        if (monster.target == null) return;

////////        // monsterName で選んだ追跡関数を実行
////////        chaseImpl?.Invoke(monster, cachedData, agent);
////////    }

////////    // =========================
////////    //  追跡アルゴリズムたち
////////    // =========================

////////    /// <summary>最短型：ターゲットへ普通に追跡</summary>
////////    private void ChaseShortest(MonsterController monster, MonsterData data, NavMeshAgent agent)
////////    {
////////        repathTimer += Time.deltaTime;
////////        if (repathTimer >= repathInterval)
////////        {
////////            Vector3 dst = new Vector3(
////////                monster.target.position.x,
////////                monster.FixedY,
////////                monster.target.position.z
////////            );
////////            agent.SetDestination(dst);
////////            repathTimer = 0f;
////////        }
////////    }

////////    /// <summary>遠回り型：中継点→ターゲットの二段構えで回り込む</summary>
////////    private void ChaseDetour(MonsterController monster, MonsterData data, NavMeshAgent agent)
////////    {
////////        // 中継点到達チェック
////////        if (inDetour)
////////        {
////////            Vector3 flat = new Vector3(
////////                monster.transform.position.x - detourPoint.x,
////////                0f,
////////                monster.transform.position.z - detourPoint.z
////////            );
////////            if (flat.sqrMagnitude <= detourReachDist * detourReachDist)
////////            {
////////                inDetour = false; // 中継点フェーズ終了
////////            }
////////        }

////////        repathTimer += Time.deltaTime;
////////        if (repathTimer < repathInterval) return;
////////        repathTimer = 0f;

////////        if (!useDetourChase)
////////        {
////////            ChaseShortest(monster, data, agent);
////////            return;
////////        }

////////        if (!inDetour)
////////        {
////////            if (TryPlanDetour(monster, agent, monster.target, out detourPoint))
////////            {
////////                agent.SetDestination(new Vector3(detourPoint.x, monster.FixedY, detourPoint.z));
////////                inDetour = true;
////////            }
////////            else
////////            {
////////                // 意味のある遠回りが作れなければ最短
////////                Vector3 dst = new Vector3(
////////                    monster.target.position.x,
////////                    monster.FixedY,
////////                    monster.target.position.z
////////                );
////////                agent.SetDestination(dst);
////////            }
////////        }
////////        else
////////        {
////////            // いまは中継点フェーズ
////////            Vector3 mid = new Vector3(detourPoint.x, monster.FixedY, detourPoint.z);
////////            agent.SetDestination(mid);
////////        }
////////    }

////////    // =========================
////////    //  補助関数
////////    // =========================

////////    /// <summary>NavMesh 経路長。失敗時は負値。</summary>
////////    private float ComputePathLength(NavMeshAgent agent, Vector3 start, Vector3 end)
////////    {
////////        var path = new NavMeshPath();
////////        if (!NavMesh.CalculatePath(start, end, NavMesh.AllAreas, path)) return -1f;
////////        if (path.status != NavMeshPathStatus.PathComplete) return -1f;

////////        float len = 0f;
////////        var c = path.corners;
////////        for (int i = 1; i < c.Length; i++)
////////        {
////////            Vector3 a = c[i - 1]; a.y = 0f;
////////            Vector3 b = c[i]; b.y = 0f;
////////            len += Vector3.Distance(a, b);
////////        }
////////        return len;
////////    }

////////    /// <summary>
////////    /// ターゲット周囲から「最短より十分に長い総距離」になる中継点を探索。
////////    /// 見つかれば outPoint を返す。
////////    /// 総距離 = (現在→中継) + (中継→ターゲット)
////////    /// </summary>
////////    private bool TryPlanDetour(MonsterController monster, NavMeshAgent agent, Transform target, out Vector3 outPoint)
////////    {
////////        outPoint = Vector3.zero;

////////        float directLen = ComputePathLength(agent, monster.transform.position, target.position);
////////        if (directLen <= 0f || float.IsInfinity(directLen)) return false;

////////        // 背面優先：ターゲット→モンスター方向を基準角に
////////        Vector3 t2m = monster.transform.position - target.position;
////////        t2m.y = 0f;
////////        if (t2m.sqrMagnitude < 1e-4f) t2m = new Vector3(1, 0, 0);
////////        float baseAngle = preferBehindTarget ? Mathf.Atan2(t2m.z, t2m.x) * Mathf.Rad2Deg : 0f;

////////        float bestLen = -1f;
////////        Vector3 bestPt = Vector3.zero;

////////        for (float r = detourRadius; r <= detourRadiusMax + 1e-3f; r += detourRadiusStep)
////////        {
////////            for (float a = 0f; a <= 180f + 1e-3f; a += detourAngleStep)
////////            {
////////                foreach (int sign in new int[] { +1, -1 })
////////                {
////////                    float deg = baseAngle + sign * a;
////////                    float rad = deg * Mathf.Deg2Rad;

////////                    Vector3 cand = new Vector3(
////////                        target.position.x + Mathf.Cos(rad) * r,
////////                        monster.FixedY,
////////                        target.position.z + Mathf.Sin(rad) * r
////////                    );

////////                    if (!NavMesh.SamplePosition(cand, out var hit, 1.5f, NavMesh.AllAreas))
////////                        continue;

////////                    float len1 = ComputePathLength(agent, monster.transform.position, hit.position);
////////                    if (len1 <= 0f) continue;
////////                    float len2 = ComputePathLength(agent, hit.position, target.position);
////////                    if (len2 <= 0f) continue;

////////                    float total = len1 + len2;

////////                    if (total >= directLen * detourGainThreshold)
////////                    {
////////                        if (bestLen < 0f || total < bestLen)
////////                        {
////////                            bestLen = total;
////////                            bestPt = hit.position;
////////                        }
////////                    }
////////                }
////////            }
////////        }

////////        if (bestLen > 0f)
////////        {
////////            outPoint = bestPt;
////////            return true;
////////        }
////////        return false;
////////    }
////////}



//////////using UnityEngine;
//////////using UnityEngine.AI;

//////////public class MonsterChaseState : MonsterBaseState
//////////{
//////////    private MonsterData cachedData;

//////////    // 経路の再設定間隔
//////////    [SerializeField] private float repathInterval = 0.25f;
//////////    private float repathTimer = 0f;

//////////    // === 案B: 条件ベースで updatePosition を true にする ===
//////////    //[SerializeField] private float stablePosEpsilon = 0.01f;   // 位置許容差 [m]
//////////    [SerializeField] private float stablePosEpsilon = 1f;   // 位置許容差 [m]
//////////    [SerializeField] private bool requirePathReady = true;    // pathPending==false を待つか
//////////    [SerializeField] private bool useTimeoutFallback = false; // 案C（フォールバック）を使うなら true
//////////    [SerializeField] private float maxWarmupSeconds = 0.05f;   // 案Cの最大待ち時間

//////////    private bool stabilizing = false;       // enable直後の安定化フェーズ中か
//////////    private float stabilizeStartTime = 0f;   // フェーズ開始時刻
//////////    private bool destinationPrimed = false; // 目的地を一度は設定したか

//////////    public override void Execute(MonsterController monster)
//////////    {
//////////        if (cachedData == null)
//////////        {
//////////            cachedData = monster.GetMyData();
//////////            if (cachedData == null) return;
//////////        }

//////////        RunChaseWithAgent(monster, cachedData);
//////////    }

//////////    private void RunChaseWithAgent(MonsterController monster, MonsterData data)
//////////    {
//////////        // NavMeshAgent を取得
//////////        var agent = monster.agent != null ? monster.agent : monster.GetComponent<NavMeshAgent>();
//////////        if (agent == null)
//////////        {
//////////            Debug.LogError("[ChaseState] NavMeshAgent が見つかりません。プレハブに追加し、通常は enabled=false にしてください。");
//////////            return;
//////////        }
//////////        monster.agent = agent;

//////////        // まだ有効化していなければ、Transform を動かさず初期化して enable
//////////        if (!agent.enabled)
//////////        {
//////////            Vector3 keep = monster.transform.position;

//////////            // 2D運用の基本設定
//////////            agent.updateRotation = false;
//////////            agent.angularSpeed = 0f;
//////////            agent.baseOffset = 0f;

//////////            // 速度系
//////////            agent.speed = data.moveSpeed;
//////////            agent.acceleration = 100f;
//////////            agent.autoBraking = true;
//////////            agent.stoppingDistance = data.attackRange;

//////////            // Transform を動かさないよう、内部だけ合わせてから enable
//////////            agent.updatePosition = false;
//////////            agent.nextPosition = keep;
//////////            agent.enabled = true;

//////////            // 念のため Transform を保持
//////////            monster.transform.position = keep;

//////////            // 条件ベース安定化フェーズ開始
//////////            stabilizing = true;
//////////            stabilizeStartTime = Time.time;
//////////            destinationPrimed = false;
//////////        }

//////////        // === 条件ベース安定化（案B / 案C） ===
//////////        //if (stabilizing)
//////////        //{
//////////        //    // 毎フレーム：内部を Transform に押し戻す（Agentの投影補正より強制）
//////////        //    agent.nextPosition = monster.transform.position;

//////////        //    // （任意）目的地を一度投げて、path が落ち着くまで待つ
//////////        //    if (monster.target != null && !destinationPrimed)
//////////        //    {
//////////        //        Vector3 dst = new Vector3(
//////////        //            monster.target.position.x,
//////////        //            monster.FixedY,
//////////        //            monster.target.position.z
//////////        //        );
//////////        //        agent.SetDestination(dst);
//////////        //        destinationPrimed = true;
//////////        //    }

//////////        //    // 安定条件の評価
//////////        //    float eps2 = stablePosEpsilon * stablePosEpsilon;
//////////        //    bool posOk = (agent.nextPosition - monster.transform.position).sqrMagnitude < eps2;
//////////        //    bool onMesh = agent.isOnNavMesh;
//////////        //    bool pathOk = !requirePathReady || !agent.pathPending;

//////////        //    if (onMesh && posOk && pathOk)
//////////        //    {
//////////        //        // 条件クリア：ここで Agent に Transform 更新を任せる
//////////        //        agent.nextPosition = monster.transform.position; // 念押し
//////////        //        agent.updatePosition = true;
//////////        //        stabilizing = false;
//////////        //    }
//////////        //    else
//////////        //    {
//////////        //        // 案C: タイムアウトフォールバック（必要な場合のみ）
//////////        //        if (useTimeoutFallback && (Time.time - stabilizeStartTime) > maxWarmupSeconds)
//////////        //        {
//////////        //            agent.nextPosition = monster.transform.position;
//////////        //            agent.updatePosition = true;
//////////        //            stabilizing = false;
//////////        //        }
//////////        //        else
//////////        //        {
//////////        //            return; // まだ安定していない → 今フレームは Transform を保持したまま抜ける
//////////        //        }
//////////        //    }
//////////        //}
//////////        if (stabilizing)
//////////        {
//////////            agent.nextPosition = monster.transform.position;

//////////            float eps2 = stablePosEpsilon * stablePosEpsilon;
//////////            bool posOk = (agent.nextPosition - monster.transform.position).sqrMagnitude < eps2;
//////////            bool onMesh = agent.isOnNavMesh;
//////////            bool pathOk = !requirePathReady || !agent.pathPending;

//////////            Debug.Log($"[Chase/Stabilize] onMesh={onMesh}, posOk={posOk}, pathOk={pathOk}, " +
//////////                      $"Δ={(agent.nextPosition - monster.transform.position).magnitude:F3}");

//////////            if (onMesh && posOk && pathOk)
//////////            {
//////////                agent.nextPosition = monster.transform.position;
//////////                agent.updatePosition = true;
//////////                stabilizing = false;
//////////                Debug.Log("[Chase/Stabilize] 条件クリア → updatePosition=true");
//////////            }
//////////            else
//////////            {
//////////                return;
//////////            }
//////////        }


//////////        // 以降は通常運転
//////////        if (monster.target == null) return;

//////////        // 目的地を一定間隔で再設定（yは固定して2D扱い）
//////////        repathTimer += Time.deltaTime;
//////////        if (repathTimer >= repathInterval)
//////////        {
//////////            Vector3 dst = new Vector3(
//////////                monster.target.position.x,
//////////                monster.FixedY,
//////////                monster.target.position.z
//////////            );
//////////            agent.SetDestination(dst);
//////////            repathTimer = 0f;
//////////        }


//////////        // ここからは NavMeshAgent が Transform を移動させる（回転は自動オフのまま）
//////////    }
//////////}



////////////using UnityEngine;
////////////using UnityEngine.AI;

////////////public class MonsterChaseState : MonsterBaseState
////////////{
////////////    private MonsterData cachedData;
////////////    private float repathInterval = 0.25f; // 経路再設定の間隔（秒）
////////////    private float repathTimer = 0f;

////////////    public override void Execute(MonsterController monster)
////////////    {
////////////        if (cachedData == null)
////////////        {
////////////            cachedData = monster.GetMyData();
////////////            if (cachedData == null)
////////////            {
////////////                Debug.LogWarning("[ChaseState] モンスターデータが取得できません");
////////////                return;
////////////            }
////////////        }

////////////        NavMeshPlanAndMove2D(monster, cachedData);
////////////    }

////////////    // NavMeshAgent は経路計算のみ担当。Transform は自前で2D移動する。
////////////    private void NavMeshPlanAndMove2D(MonsterController monster, MonsterData data)
////////////    {
////////////        // Agent を用意（無ければ追加）
////////////        if (monster.agent == null)
////////////        {
////////////            var agent = monster.gameObject.GetComponent<NavMeshAgent>();
////////////            if (agent == null)
////////////            {
////////////                Vector3 keep = monster.transform.position;
////////////                agent = monster.gameObject.AddComponent<NavMeshAgent>();
////////////                Debug.Log("[ChaseState] NavMeshAgent を動的に追加しました");

////////////                // 追加直後のスナップを抑止するため一旦無効化して初期化
////////////                agent.enabled = false;

////////////                // Transform を Agent に動かさせない（座標スナップ防止）
////////////                agent.updatePosition = false;
////////////                agent.updateRotation = false;
////////////                agent.angularSpeed   = 0f;
////////////                agent.baseOffset     = 0f; // 2D 前提

////////////                // 経路計算用の基本パラメータ
////////////                agent.speed            = data.moveSpeed;
////////////                agent.acceleration     = 100f;
////////////                agent.autoBraking      = true;
////////////                agent.stoppingDistance = data.attackRange;

////////////                // 内部だけ NavMesh 上に載せる（Transform は保持）
////////////                NavMeshHit hit;
////////////                if (NavMesh.SamplePosition(keep, out hit, 2.0f, NavMesh.AllAreas))
////////////                {
////////////                    // Warp は Transform も動かすが、enabled=false の今は内部更新のみになる
////////////                    agent.Warp(hit.position);
////////////                }
////////////                // Transform は元の位置を保持
////////////                monster.transform.position = keep;

////////////                // 内部 nextPosition を Transform に同期
////////////                agent.nextPosition = keep;

////////////                // 初期化完了後に有効化
////////////                agent.enabled = true;

////////////                // デバッグ
////////////                // Debug.Log("[ChaseState] enabled 後 Transform: " + monster.transform.position.ToString("F3"));
////////////                // Debug.Log("[ChaseState] enabled 後 nextPosition: " + agent.nextPosition.ToString("F3"));
////////////            }

////////////            monster.agent = agent;
////////////        }

////////////        var a = monster.agent;
////////////        if (a == null) return;
////////////        if (monster.target == null) return;

////////////        // 目的地を一定間隔で再設定（y は固定して 2D 的に扱う）
////////////        repathTimer += Time.deltaTime;
////////////        if (repathTimer >= repathInterval)
////////////        {
////////////            Vector3 dst = new Vector3(
////////////                monster.target.position.x,
////////////                monster.FixedY,
////////////                monster.target.position.z
////////////            );
////////////            a.SetDestination(dst);
////////////            repathTimer = 0f;
////////////        }

////////////        // -----------------------
////////////        // ここから自前の 2D 移動
////////////        // -----------------------

////////////        // desiredVelocity を優先して滑らかに追従（無ければ steeringTarget ベース）
////////////        Vector3 desired = a.desiredVelocity;
////////////        Vector2 vel2;

////////////        if (desired.sqrMagnitude > 1e-6f)
////////////        {
////////////            vel2 = new Vector2(desired.x, desired.z);
////////////        }
////////////        else
////////////        {
////////////            Vector3 steer = a.hasPath ? a.steeringTarget : monster.transform.position;
////////////            Vector2 my2   = monster.Pos2();
////////////            Vector2 st2   = new Vector2(steer.x, steer.z);
////////////            vel2 = MonsterController.Dir2(my2, st2) * data.moveSpeed;
////////////        }

////////////        // 速度を moveSpeed にクランプしつつ前進
////////////        float maxSpeed = Mathf.Max(0.01f, data.moveSpeed);
////////////        if (vel2.magnitude > maxSpeed) vel2 = vel2.normalized * maxSpeed;

////////////        Vector2 next = monster.Pos2() + vel2 * Time.deltaTime;

////////////        // Transform を 2D で更新（y は固定）
////////////        monster.SetPos2(next);

////////////        // Agent の内部位置を Transform に同期（ズレ防止）
////////////        a.nextPosition = monster.transform.position;
////////////    }
////////////}