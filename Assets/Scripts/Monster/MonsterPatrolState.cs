using UnityEngine;

public class MonsterPatrolState : MonsterBaseState
{
    private MonsterData cachedData;
    private bool initialized = false;

    // 2Dターゲット
    private Vector2? currentTarget2D = null;
    private float waitTimer = 0f;
    private readonly float waitDuration = 0.1f;
    private readonly float arrivalThreshold = 0.3f;

    // 定点往復
    private bool goingToB = true;
    private Vector2 pointA2D;
    private Vector2 pointB2D;
    private bool fixedPointInitialized = false;

    // 円周巡回
    private float circleAngle = 0f;
    private bool circleInitialized = false;

    // 停止用（パターン未指定時のアンカー）
    private bool idleAnchored = false;
    private Vector2 idleAnchor2D;

    [SerializeField, Range(0f, 1f)]
    private float changeFacingProbEachIdle = 0.6f; // いまは未使用（将来の向き変更で使用予定）

    // 実装セレクタ
    private System.Action<MonsterController, MonsterData> patrolImpl;

    public override void Execute(MonsterController monster)
    {
        // Patrol 中は NavMeshAgent を使わない前提
        if (monster.agent != null && monster.agent.enabled)
        {
            monster.agent.enabled = false; // Chase に入るまで無効化
        }

        if (!initialized)
        {
            cachedData = monster.GetMyData();
            if (cachedData == null)
            {
                Debug.LogWarning($"{monster.monsterName} のデータが取得できません");
                return;
            }

            // ★ MonsterName ベースでパターン選択（DBの patrolPattern / enum には依存しない）
            switch (monster.monsterName)
            {
                case "Base":
                    patrolImpl = CircularTour; // デモ用に円運動
                    break;
                case "HP":
                    //patrolImpl = CircularTour;
                    patrolImpl = RandomPatrol;
                    break;
                default:
                    patrolImpl = RandomPatrol; // 既定はランダム徘徊
                    break;
            }

            initialized = true;
        }

        // 巡回しない場合はその場固定
        if (patrolImpl == null)
        {
            if (!idleAnchored)
            {
                idleAnchor2D = monster.Pos2();
                monster.SetPos2(idleAnchor2D);

                if (monster.agent != null && monster.agent.enabled)
                {
                    monster.agent.isStopped = true;
                    monster.agent.ResetPath();
                    monster.agent.velocity = Vector3.zero;
                }
                idleAnchored = true;
            }
            monster.SetPos2(idleAnchor2D);
            return;
        }

        idleAnchored = false;
        patrolImpl.Invoke(monster, cachedData);
    }

    // ランダム巡回（2D）
    private void RandomPatrol(MonsterController monster, MonsterData data)
    {
        if (currentTarget2D == null)
        {
            Vector2 rnd = Random.insideUnitCircle * data.patrolActionRange;
            Vector2 tgt2 = monster.Spawn2() + rnd;
            currentTarget2D = tgt2;
        }

        Vector2 my2 = monster.Pos2();
        Vector2 tar2 = currentTarget2D.Value;
        float distance = MonsterController.Dist2(my2, tar2);

        if (distance < arrivalThreshold)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitDuration)
            {
                currentTarget2D = null;
                waitTimer = 0f;
            }
            return;
        }

        // ★ 実効移動速度（恒久/生存バフを含む）で移動
        Vector2 dir2 = MonsterController.Dir2(my2, tar2);
        monster.SetPos2(my2 + dir2 * monster.CurrentMoveSpeed * Time.deltaTime);
    }

    // 定点往復（左右）
    private void FixedPointRoundTrip(MonsterController monster, MonsterData data)
    {
        if (!fixedPointInitialized)
        {
            float r = data.patrolActionRange;
            Vector2 sp = monster.Spawn2();
            pointA2D = sp + new Vector2(-r, 0f);
            pointB2D = sp + new Vector2(+r, 0f);
            fixedPointInitialized = true;
            currentTarget2D = pointB2D;
        }

        if (currentTarget2D == null)
            currentTarget2D = goingToB ? pointB2D : pointA2D;

        Vector2 my2 = monster.Pos2();
        Vector2 tar2 = currentTarget2D.Value;
        float distance = MonsterController.Dist2(my2, tar2);

        if (distance < arrivalThreshold)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitDuration)
            {
                goingToB = !goingToB;
                currentTarget2D = null;
                waitTimer = 0f;
            }
            return;
        }

        // ★ 実効移動速度
        Vector2 dir2 = MonsterController.Dir2(my2, tar2);
        monster.SetPos2(my2 + dir2 * monster.CurrentMoveSpeed * Time.deltaTime);
    }

    // 円周巡回
    private void CircularTour(MonsterController monster, MonsterData data)
    {
        float r = Mathf.Max(0.01f, data.patrolActionRange);

        if (!circleInitialized)
        {
            Vector2 fromCenter = monster.Pos2() - monster.Spawn2();
            circleAngle = Mathf.Atan2(fromCenter.y, fromCenter.x);
            circleInitialized = true;
        }

        // ω = v / r （vは実効速度）
        float omega = monster.CurrentMoveSpeed / r;

        circleAngle += omega * Time.deltaTime;
        if (circleAngle > Mathf.PI * 2f) circleAngle -= Mathf.PI * 2f;

        Vector2 target2 = monster.Spawn2()
                        + new Vector2(Mathf.Cos(circleAngle), Mathf.Sin(circleAngle)) * r;

        Vector2 my2 = monster.Pos2();
        Vector2 step = Vector2.MoveTowards(my2, target2, monster.CurrentMoveSpeed * Time.deltaTime);
        monster.SetPos2(step);
    }
}


//using UnityEngine;

//public class MonsterPatrolState : MonsterBaseState
//{
//    private MonsterData cachedData;
//    private bool initialized = false;

//    // 2Dターゲット
//    private Vector2? currentTarget2D = null;
//    private float waitTimer = 0f;
//    private readonly float waitDuration = 0.1f;
//    private readonly float arrivalThreshold = 0.3f;

//    // 定点往復
//    private bool goingToB = true;
//    private Vector2 pointA2D;
//    private Vector2 pointB2D;
//    private bool fixedPointInitialized = false;

//    // 円周巡回
//    private float circleAngle = 0f;
//    private bool circleInitialized = false;

//    // 停止用
//    private bool idleAnchored = false;
//    private Vector2 idleAnchor2D;

//    [SerializeField, Range(0f, 1f)] private float changeFacingProbEachIdle = 0.6f;

//    // 実装セレクタ
//    private System.Action<MonsterController, MonsterData> patrolImpl;

//    public override void Execute(MonsterController monster)
//    {
//        // Patrol 中は NavMeshAgent を使わない前提
//        if (monster.agent != null && monster.agent.enabled)
//        {
//            monster.agent.enabled = false; // Chase に入るまで無効化
//        }

//        if (!initialized)
//        {
//            cachedData = monster.GetMyData();
//            if (cachedData == null)
//            {
//                Debug.LogWarning($"{monster.monsterName} のデータが取得できません");
//                return;
//            }

//            switch (monster.monsterName)
//            {
//                case "Base":
//                    patrolImpl = CircularTour; // デモ用
//                    break;
//                case "HP":
//                    patrolImpl = CircularTour;
//                    break;
//                default:
//                    patrolImpl = RandomPatrol;
//                    break;
//            }

//            initialized = true;
//        }

//        // 巡回しない場合はその場固定
//        if (patrolImpl == null)
//        {
//            if (!idleAnchored)
//            {
//                idleAnchor2D = monster.Pos2();
//                monster.SetPos2(idleAnchor2D);

//                if (monster.agent != null && monster.agent.enabled)
//                {
//                    monster.agent.isStopped = true;
//                    monster.agent.ResetPath();
//                    monster.agent.velocity = Vector3.zero;
//                }
//                idleAnchored = true;
//            }
//            monster.SetPos2(idleAnchor2D);
//            return;
//        }

//        idleAnchored = false;
//        patrolImpl.Invoke(monster, cachedData);
//    }

//    // ランダム巡回（2D）
//    private void RandomPatrol(MonsterController monster, MonsterData data)
//    {
//        if (currentTarget2D == null)
//        {
//            Vector2 rnd = Random.insideUnitCircle * data.patrolActionRange;
//            Vector2 tgt2 = monster.Spawn2() + rnd;
//            currentTarget2D = tgt2;
//        }

//        Vector2 my2 = monster.Pos2();
//        Vector2 tar2 = currentTarget2D.Value;
//        float distance = MonsterController.Dist2(my2, tar2);
//        if (distance < arrivalThreshold)
//        {
//            waitTimer += Time.deltaTime;
//            if (waitTimer >= waitDuration)
//            {
//                currentTarget2D = null;
//                waitTimer = 0f;
//            }
//            return;
//        }

//        // ★ 実効移動速度を使用
//        Vector2 dir2 = MonsterController.Dir2(my2, tar2);
//        monster.SetPos2(my2 + dir2 * monster.CurrentMoveSpeed * Time.deltaTime);
//    }

//    // 定点往復（左右）
//    private void FixedPointRoundTrip(MonsterController monster, MonsterData data)
//    {
//        if (!fixedPointInitialized)
//        {
//            float r = data.patrolActionRange;
//            Vector2 sp = monster.Spawn2();
//            pointA2D = sp + new Vector2(-r, 0f);
//            pointB2D = sp + new Vector2(+r, 0f);
//            fixedPointInitialized = true;
//            currentTarget2D = pointB2D;
//        }

//        if (currentTarget2D == null)
//            currentTarget2D = goingToB ? pointB2D : pointA2D;

//        Vector2 my2 = monster.Pos2();
//        Vector2 tar2 = currentTarget2D.Value;
//        float distance = MonsterController.Dist2(my2, tar2);
//        if (distance < arrivalThreshold)
//        {
//            waitTimer += Time.deltaTime;
//            if (waitTimer >= waitDuration)
//            {
//                goingToB = !goingToB;
//                currentTarget2D = null;
//                waitTimer = 0f;
//            }
//            return;
//        }

//        // ★ 実効移動速度
//        Vector2 dir2 = MonsterController.Dir2(my2, tar2);
//        monster.SetPos2(my2 + dir2 * monster.CurrentMoveSpeed * Time.deltaTime);
//    }

//    // 円周巡回
//    private void CircularTour(MonsterController monster, MonsterData data)
//    {
//        float r = Mathf.Max(0.01f, data.patrolActionRange);

//        if (!circleInitialized)
//        {
//            Vector2 fromCenter = monster.Pos2() - monster.Spawn2();
//            circleAngle = Mathf.Atan2(fromCenter.y, fromCenter.x);
//            circleInitialized = true;
//        }

//        // ω = v / r （vは実効速度）
//        float omega = monster.CurrentMoveSpeed / r;

//        circleAngle += omega * Time.deltaTime;
//        if (circleAngle > Mathf.PI * 2f) circleAngle -= Mathf.PI * 2f;

//        Vector2 target2 = monster.Spawn2()
//                        + new Vector2(Mathf.Cos(circleAngle), Mathf.Sin(circleAngle)) * r;

//        Vector2 my2 = monster.Pos2();
//        Vector2 step = Vector2.MoveTowards(my2, target2, monster.CurrentMoveSpeed * Time.deltaTime);
//        monster.SetPos2(step);
//    }
//}


////using UnityEngine;

////public class MonsterPatrolState : MonsterBaseState
////{
////    private MonsterData cachedData;
////    private bool initialized = false;

////    // 2D化：ターゲットは Vector2（x,z）
////    private Vector2? currentTarget2D = null;
////    private float waitTimer = 0f;
////    private readonly float waitDuration = 0.1f;
////    private readonly float arrivalThreshold = 0.3f;

////    // --- 定点往復用（2D） ---
////    private bool goingToB = true;                 // 現在Bに向かっているか
////    private Vector2 pointA2D;                     // A側の目標（2D）
////    private Vector2 pointB2D;                     // B側の目標（2D）
////    private bool fixedPointInitialized = false;   // A/B の初期化済みフラグ

////    // --- 円周巡回用 ---
////    private float circleAngle = 0f;               // 現在角度[rad]
////    private bool circleInitialized = false;       // 初期化フラグ

////    // 立ち止まり用フラグ
////    private bool idleAnchored = false;
////    private Vector2 idleAnchor2D;

////    // お好みで：一定確率で“向きを変える”演出（未使用でも保持）
////    [SerializeField, Range(0f, 1f)] private float changeFacingProbEachIdle = 0.6f;

////    // どのPatrol関数を使うかを保持
////    private System.Action<MonsterController, MonsterData> patrolImpl;

////    public override void Execute(MonsterController monster)
////    {
////        // Patrol 中は NavMeshAgent を使わない前提
////        if (monster.agent != null && monster.agent.enabled)
////        {
////            monster.agent.enabled = false; // Chase に入るまで無効化
////        }

////        // 初期化（一度だけ）
////        if (!initialized)
////        {
////            cachedData = monster.GetMyData();
////            if (cachedData == null)
////            {
////                Debug.LogWarning($"{monster.monsterName} のデータが取得できません");
////                return;
////            }

////            // モンスター名で巡回パターンを選択（必要に応じて変更）
////            switch (monster.monsterName)
////            {
////                case "Base":
////                    //patrolImpl = null;            // 完全停止したい場合
////                    //patrolImpl = RandomPatrol;    // ランダム徘徊
////                    patrolImpl = CircularTour;      // 円周巡回
////                    break;

////                case "HP":
////                    patrolImpl = CircularTour;
////                    break;

////                default:
////                    patrolImpl = RandomPatrol;
////                    break;
////            }

////            initialized = true;
////        }

////        // 巡回しない場合は完全停止
////        if (patrolImpl == null)
////        {
////            if (!idleAnchored)
////            {
////                idleAnchor2D = monster.Pos2();
////                monster.SetPos2(idleAnchor2D);

////                if (monster.agent != null && monster.agent.enabled)
////                {
////                    monster.agent.isStopped = true;
////                    monster.agent.ResetPath();
////                    monster.agent.velocity = Vector3.zero;
////                }

////                idleAnchored = true;
////            }

////            monster.SetPos2(idleAnchor2D);
////            return;
////        }

////        // 巡回実行
////        idleAnchored = false;
////        patrolImpl.Invoke(monster, cachedData);
////    }

////    // ─────────────────────────────
////    // ランダム巡回（2D）
////    // ─────────────────────────────
////    private void RandomPatrol(MonsterController monster, MonsterData data)
////    {
////        if (currentTarget2D == null)
////        {
////            Vector2 rnd = Random.insideUnitCircle * data.patrolActionRange;
////            Vector2 tgt2 = monster.Spawn2() + rnd;
////            currentTarget2D = tgt2;
////            Debug.Log($"[PatrolAroundSpawn] {data.monsterName} → 新しい目標2D: {tgt2}");
////        }

////        // 2D到達判定
////        Vector2 my2 = monster.Pos2();
////        Vector2 tar2 = currentTarget2D.Value;
////        float distance = MonsterController.Dist2(my2, tar2);
////        if (distance < arrivalThreshold)
////        {
////            waitTimer += Time.deltaTime;
////            if (waitTimer >= waitDuration)
////            {
////                currentTarget2D = null; // 再抽選許可
////                waitTimer = 0f;
////            }
////            return;
////        }

////        // 2D移動（★実効移動速度を使用）
////        Vector2 dir2 = MonsterController.Dir2(my2, tar2);
////        monster.SetPos2(my2 + dir2 * monster.CurrentMoveSpeed * Time.deltaTime);
////        // 回転は2Dでは不要
////    }

////    // ─────────────────────────────
////    // 定点往復（spawnPoint を中心に左右へ往復）[2D]
////    // ─────────────────────────────
////    private void FixedPointRoundTrip(MonsterController monster, MonsterData data)
////    {
////        if (!fixedPointInitialized)
////        {
////            float r = data.patrolActionRange;
////            Vector2 sp = monster.Spawn2();
////            pointA2D = sp + new Vector2(-r, 0f);
////            pointB2D = sp + new Vector2(+r, 0f);
////            fixedPointInitialized = true;

////            currentTarget2D = pointB2D; // まずはBへ
////        }

////        if (currentTarget2D == null)
////            currentTarget2D = goingToB ? pointB2D : pointA2D;

////        Vector2 my2 = monster.Pos2();
////        Vector2 tar2 = currentTarget2D.Value;
////        float distance = MonsterController.Dist2(my2, tar2);
////        if (distance < arrivalThreshold)
////        {
////            waitTimer += Time.deltaTime;
////            if (waitTimer >= waitDuration)
////            {
////                goingToB = !goingToB;
////                currentTarget2D = null;
////                waitTimer = 0f;
////            }
////            return;
////        }

////        // ★実効移動速度を使用
////        Vector2 dir2 = MonsterController.Dir2(my2, tar2);
////        monster.SetPos2(my2 + dir2 * monster.CurrentMoveSpeed * Time.deltaTime);
////        // 回転は2Dでは不要
////    }

////    // ─────────────────────────────
////    // 円周巡回（spawnPoint を中心に patrolActionRange の円を周回）[2D]
////    // ─────────────────────────────
////    private void CircularTour(MonsterController monster, MonsterData data)
////    {
////        // 半径 r（ゼロ割り防止）
////        float r = Mathf.Max(0.01f, data.patrolActionRange);

////        // 初期化：現在位置→spawnPoint からの偏角を初期角度に（2D）
////        if (!circleInitialized)
////        {
////            Vector2 fromCenter = monster.Pos2() - monster.Spawn2();
////            circleAngle = Mathf.Atan2(fromCenter.y, fromCenter.x); // y=Z
////            circleInitialized = true;
////        }

////        // 角速度 ω = v / r（周回速度が「実効移動速度」に一致）
////        float omega = monster.CurrentMoveSpeed / r;

////        // 角度更新（CCW）
////        circleAngle += omega * Time.deltaTime;
////        if (circleAngle > Mathf.PI * 2f) circleAngle -= Mathf.PI * 2f;

////        // 目標円上位置（2D）
////        Vector2 target2 = monster.Spawn2()
////                        + new Vector2(Mathf.Cos(circleAngle), Mathf.Sin(circleAngle)) * r;

////        // 位置更新（スムーズ追従 / ★実効移動速度）
////        Vector2 my2 = monster.Pos2();
////        Vector2 step = Vector2.MoveTowards(my2, target2, monster.CurrentMoveSpeed * Time.deltaTime);
////        monster.SetPos2(step);

////        // 回転は2Dでは不要
////    }
////}


//////using UnityEngine;

//////public class MonsterPatrolState : MonsterBaseState
//////{
//////    private MonsterData cachedData;
//////    private bool initialized = false;

//////    // 2D化：ターゲットは Vector2（x,z）
//////    private Vector2? currentTarget2D = null;
//////    private float waitTimer = 0f;
//////    private readonly float waitDuration = 0.1f;
//////    private readonly float arrivalThreshold = 0.3f;

//////    // --- 定点往復用（2D） ---
//////    private bool goingToB = true;            // 現在Bに向かっているか
//////    private Vector2 pointA2D;                // A側の目標（2D）
//////    private Vector2 pointB2D;                // B側の目標（2D）
//////    private bool fixedPointInitialized = false; // A/B の初期化済みフラグ

//////    // --- 円周巡回用 ---
//////    private float circleAngle = 0f;          // 現在角度[rad]
//////    private bool circleInitialized = false;  // 初期化フラグ

//////    // 立ち止まり用フラグ
//////    private bool idleAnchored = false;
//////    private Vector2 idleAnchor2D;
//////    //// --- 揺れ回転（スムーズ）用 ---
//////    //private int shakePhase = -1;                        // -1=揺れなし, 0=+偏向中, 1=180に戻す, 2=-偏向中, 3=180に戻す
//////    //private Quaternion targetRotation = Quaternion.Euler(0f, 180f, 0f); // 回転の目標値
//////    //private float posOffsetDeg = 0f;                    // 正の方向のランダムオフセット（0～20）
//////    //private float negOffsetDeg = 0f;                    // 負の方向のランダムオフセット（0～20）
//////    //private float holdTimer = 0f;                       // 各フェーズでの停止時間計測用
//////    //// 調整用パラメータ
//////    //[SerializeField] private float rotationSpeedDeg = 10f; // 回転スピード（度/秒）
//////    //[SerializeField] private float rotationHoldSec = 0f;   // 各フェーズで角度に到達したあと溜める時間


//////    // お好みで：一定確率で“向きを変える”演出
//////    [SerializeField, Range(0f, 1f)] private float changeFacingProbEachIdle = 0.6f;


//////    // どのPatrol関数を使うかを保持
//////    private System.Action<MonsterController, MonsterData> patrolImpl;

//////    //public override void Execute(MonsterController monster)
//////    //{
//////    //    // 初期化処理：一度だけ
//////    //    if (!initialized)
//////    //    {
//////    //        cachedData = monster.GetMyData();
//////    //        if (cachedData == null)
//////    //        {
//////    //            Debug.LogWarning($"{monster.monsterName} のデータが取得できません");
//////    //            return;
//////    //        }

//////    //        switch (monster.monsterName)
//////    //        {
//////    //            case "Base":
//////    //                patrolImpl = null;         // 他は必要に応じて切替
//////    //                //patrolImpl = RandomPatrol;         // 他は必要に応じて切替
//////    //                //patrolImpl = FixedPointRoundTrip;
//////    //                //patrolImpl = CircularTour;
//////    //                break;

//////    //            case "HP":
//////    //                patrolImpl = CircularTour;
//////    //                break;

//////    //            default:
//////    //                patrolImpl = RandomPatrol;
//////    //                break;
//////    //        }

//////    //        initialized = true;
//////    //    }

//////    //    // 毎フレーム：選ばれた実装を呼ぶ（2D）
//////    //    //(patrolImpl ?? RandomPatrol)(monster, cachedData);
//////    //    // 巡回関数が設定されているときだけ実行
//////    //    patrolImpl?.Invoke(monster, cachedData);
//////    //}
//////    public override void Execute(MonsterController monster)
//////    {
//////        if (monster.agent != null && monster.agent.enabled)
//////        {
//////            monster.agent.enabled = false; // Chase に入るまで無効化
//////        }

//////        // 初期化（一度だけ）
//////        if (!initialized)
//////        {
//////            cachedData = monster.GetMyData();
//////            if (cachedData == null)
//////            {
//////                Debug.LogWarning($"{monster.monsterName} のデータが取得できません");
//////                return;
//////            }

//////            // モンスター名で巡回パターンを選択
//////            switch (monster.monsterName)
//////            {
//////                case "Base":
//////                    // 立ち止まり型: 巡回しない
//////                    //patrolImpl = RandomPatrol;
//////                    patrolImpl = CircularTour;
//////                    //patrolImpl = null;
//////                    break;

//////                case "HP":
//////                    patrolImpl = CircularTour;
//////                    break;

//////                default:
//////                    patrolImpl = RandomPatrol;
//////                    break;
//////            }

//////            initialized = true;
//////        }

//////        // 巡回しない場合は、NavMeshや慣性を含めて完全停止させる
//////        if (patrolImpl == null)
//////        {
//////            // 初回のみアンカーを確定し、エージェントを停止
//////            if (!idleAnchored)
//////            {
//////                idleAnchor2D = monster.Pos2();
//////                monster.SetPos2(idleAnchor2D);

//////                if (monster.agent != null && monster.agent.enabled)
//////                {
//////                    monster.agent.isStopped = true;
//////                    monster.agent.ResetPath();
//////                    monster.agent.velocity = Vector3.zero;
//////                }

//////                idleAnchored = true;
//////            }

//////            // 念のため毎フレーム位置をアンカーに固定
//////            monster.SetPos2(idleAnchor2D);
//////            return; // ここで終了（移動・回転は一切しない）
//////        }

//////        // 巡回する場合はアンカー状態を解除して通常処理
//////        idleAnchored = false;
//////        patrolImpl.Invoke(monster, cachedData);
//////    }

//////    //private void Patrol(MonsterController monster, MonsterData data)
//////    //{
//////    //    Debug.LogWarning("Patrolが呼ばれた");
//////    //}

//////    // ランダム巡回（2D）
//////    private void RandomPatrol(MonsterController monster, MonsterData data)
//////    {
//////        if (currentTarget2D == null)
//////        {
//////            Vector2 rnd = Random.insideUnitCircle * data.patrolActionRange;
//////            Vector2 tgt2 = monster.Spawn2() + rnd;
//////            currentTarget2D = tgt2;
//////            Debug.Log($"[PatrolAroundSpawn] {data.monsterName} → 新しい目標2D: {tgt2}");
//////        }

//////        // 2D到達判定
//////        Vector2 my2 = monster.Pos2();
//////        Vector2 tar2 = currentTarget2D.Value;
//////        float distance = MonsterController.Dist2(my2, tar2);
//////        if (distance < arrivalThreshold)
//////        {
//////            waitTimer += Time.deltaTime;
//////            if (waitTimer >= waitDuration)
//////            {
//////                currentTarget2D = null; // 再抽選許可
//////                waitTimer = 0f;
//////            }
//////            return;
//////        }

//////        // 2D移動
//////        Vector2 dir2 = MonsterController.Dir2(my2, tar2);
//////        monster.SetPos2(my2 + dir2 * data.moveSpeed * Time.deltaTime);
//////        // 回転は2Dでは不要（触らない）
//////    }

//////    // 定点往復（spawnPoint を中心に左右へ往復）[2D]
//////    private void FixedPointRoundTrip(MonsterController monster, MonsterData data)
//////    {
//////        if (!fixedPointInitialized)
//////        {
//////            float r = cachedData.patrolActionRange;
//////            Vector2 sp = monster.Spawn2();
//////            pointA2D = sp + new Vector2(-r, 0f);
//////            pointB2D = sp + new Vector2(+r, 0f);
//////            fixedPointInitialized = true;

//////            currentTarget2D = pointB2D; // まずはBへ
//////        }

//////        if (currentTarget2D == null)
//////            currentTarget2D = goingToB ? pointB2D : pointA2D;

//////        Vector2 my2 = monster.Pos2();
//////        Vector2 tar2 = currentTarget2D.Value;
//////        float distance = MonsterController.Dist2(my2, tar2);
//////        if (distance < arrivalThreshold)
//////        {
//////            waitTimer += Time.deltaTime;
//////            if (waitTimer >= waitDuration)
//////            {
//////                goingToB = !goingToB;
//////                currentTarget2D = null;
//////                waitTimer = 0f;
//////            }
//////            return;
//////        }

//////        Vector2 dir2 = MonsterController.Dir2(my2, tar2);
//////        monster.SetPos2(my2 + dir2 * cachedData.moveSpeed * Time.deltaTime);
//////        // 回転は2Dでは不要
//////    }

//////    // 円周巡回（spawnPoint を中心に patrolActionRange の円を周回）[2D]
//////    private void CircularTour(MonsterController monster, MonsterData data)
//////    {
//////        // 半径 r（ゼロ割り防止）
//////        float r = Mathf.Max(0.01f, data.patrolActionRange);

//////        // 初期化：現在位置→spawnPoint からの偏角を初期角度に（2D）
//////        if (!circleInitialized)
//////        {
//////            Vector2 fromCenter = monster.Pos2() - monster.Spawn2();
//////            circleAngle = Mathf.Atan2(fromCenter.y, fromCenter.x); // y=Z
//////            circleInitialized = true;
//////        }

//////        // 角速度 ω = v / r（周回速度が moveSpeed に一致）
//////        float omega = data.moveSpeed / r;

//////        // 角度更新（CCW）
//////        circleAngle += omega * Time.deltaTime;
//////        if (circleAngle > Mathf.PI * 2f) circleAngle -= Mathf.PI * 2f;

//////        // 目標円上位置（2D）
//////        Vector2 target2 = monster.Spawn2()
//////                        + new Vector2(Mathf.Cos(circleAngle), Mathf.Sin(circleAngle)) * r;

//////        // 位置更新（スムーズ追従）
//////        Vector2 my2 = monster.Pos2();
//////        Vector2 step = Vector2.MoveTowards(my2, target2, data.moveSpeed * Time.deltaTime);
//////        monster.SetPos2(step);

//////        // 回転は2Dでは不要
//////    }

//////    //// ランダム巡回(2D) + 到達後に「+偏向→180→-偏向→180」をスムーズ回転してから次へ
//////    //private void RandomPatrolWithRotation(MonsterController monster, MonsterData data)
//////    //{
//////    //    if (currentTarget2D == null)
//////    //    {
//////    //        Vector2 rnd = Random.insideUnitCircle * data.patrolActionRange;
//////    //        Vector2 tgt2 = monster.Spawn2() + rnd;
//////    //        currentTarget2D = tgt2;
//////    //    }

//////    //    Vector2 my2 = monster.Pos2();
//////    //    Vector2 tar2 = currentTarget2D.Value;
//////    //    float distance = MonsterController.Dist2(my2, tar2);

//////    //    if (distance < arrivalThreshold)
//////    //    {
//////    //        if (shakePhase == -1)
//////    //        {
//////    //            posOffsetDeg = Random.Range(0f, 20f);
//////    //            negOffsetDeg = Random.Range(0f, 20f);
//////    //            targetRotation = Quaternion.Euler(0f, 180f + posOffsetDeg, 0f);
//////    //            shakePhase = 0;
//////    //            holdTimer = 0f;
//////    //        }

//////    //        monster.transform.rotation = Quaternion.RotateTowards(
//////    //            monster.transform.rotation,
//////    //            targetRotation,
//////    //            rotationSpeedDeg * Time.deltaTime
//////    //        );

//////    //        if (Quaternion.Angle(monster.transform.rotation, targetRotation) <= 0.5f)
//////    //        {
//////    //            holdTimer += Time.deltaTime;
//////    //            if (holdTimer >= rotationHoldSec)
//////    //            {
//////    //                holdTimer = 0f;
//////    //                switch (shakePhase)
//////    //                {
//////    //                    case 0:
//////    //                        targetRotation = Quaternion.Euler(0f, 180f, 0f);
//////    //                        shakePhase = 1;
//////    //                        break;
//////    //                    case 1:
//////    //                        targetRotation = Quaternion.Euler(0f, 180f - negOffsetDeg, 0f);
//////    //                        shakePhase = 2;
//////    //                        break;
//////    //                    case 2:
//////    //                        targetRotation = Quaternion.Euler(0f, 180f, 0f);
//////    //                        shakePhase = 3;
//////    //                        break;
//////    //                    case 3:
//////    //                        currentTarget2D = null;
//////    //                        shakePhase = -1;
//////    //                        break;
//////    //                }
//////    //            }
//////    //        }

//////    //        return; // 揺れが終わるまで移動しない
//////    //    }

//////    //    // 通常移動
//////    //    Vector2 dir2 = MonsterController.Dir2(my2, tar2);
//////    //    monster.SetPos2(my2 + dir2 * data.moveSpeed * Time.deltaTime);

//////    //    // 移動中は揺れ状態をリセット
//////    //    if (shakePhase != -1)
//////    //    {
//////    //        shakePhase = -1;
//////    //        holdTimer = 0f;
//////    //        targetRotation = Quaternion.Euler(0f, 180f, 0f);
//////    //    }
//////    //}



//////}


////////using UnityEngine;

////////public class MonsterPatrolState : MonsterBaseState
////////{
////////    private MonsterData cachedData;
////////    private bool initialized = false;

////////    private Vector3? currentTarget = null;
////////    private float waitTimer = 0f;
////////    private readonly float waitDuration = 0.1f;
////////    private readonly float arrivalThreshold = 0.3f;

////////    // --- 定点往復用フィールド ---
////////    private bool goingToB = true;          // 現在Bに向かっているか
////////    private Vector3 pointA;                // A側の目標
////////    private Vector3 pointB;                // B側の目標
////////    private bool fixedPointInitialized = false; // A/B の初期化済みフラグ

////////    // --- 円周巡回用 ---
////////    private float circleAngle = 0f;         // 現在角度[rad]
////////    private bool circleInitialized = false; // 初期化フラグ

////////    // どのPatrol関数を使うかを保持
////////    private System.Action<MonsterController, MonsterData> patrolImpl;

////////    // Start is called once before the first execution of Update after the MonoBehaviour is created
////////    void Start()
////////    {

////////    }

////////    // Update is called once per frame
////////    void Update()
////////    {

////////    }

////////    public override void Execute(MonsterController monster)
////////    {
////////        // 初期化処理：一度だけ
////////        if (!initialized)
////////        {
////////            cachedData = monster.GetMyData();

////////            if (cachedData == null)
////////            {
////////                Debug.LogWarning($"{monster.monsterName} のデータが取得できません");
////////                return;
////////            }

////////            switch(monster.monsterName)
////////            {
////////                case "Base":
////////                    patrolImpl = RandomPatrol;
////////                    //patrolImpl = FixedPointRoundTrip;
////////                    //patrolImpl = CircularTour;
////////                    break;

////////                case "HP":
////////                    patrolImpl = Patrol;
////////                    break;
////////            }

////////            //Debug.Log($"[cachedData]" + $"名前: {cachedData.monsterName}" + $"HP: {cachedData.maxHP}" +
////////            //    $"移動速度: {cachedData.moveSpeed}" + $"攻撃力: {cachedData.attackPower}" + 
////////            //    $"攻撃回数: {cachedData.attackCount}" + $"攻撃クールタイム: {cachedData.attackCooldown}" + 
////////            //    $"巡回中行動可能範囲: {cachedData.patrolActionRange}" + $"巡回範囲: {cachedData.patrolRange}" +
////////            //    $"スポーン時間: {cachedData.spawnTime}");

////////            initialized = true;
////////        }

////////        // 毎フレーム：選ばれた実装を呼ぶ
////////        (patrolImpl ?? RandomPatrol)(monster, cachedData);
////////        //(patrolImpl ?? FixedPointRoundTrip)(monster, cachedData);

////////        // 条件分岐でどの関数を実行するか決める
////////        // さらに、ここで関数を実行しきる

////////        //PatrolAroundSpawn(monster, cachedData);
////////    }

////////    private void Patrol(MonsterController monster, MonsterData data)
////////    {
////////        Debug.LogWarning("Patrolが呼ばれた");
////////    }

////////    private void RandomPatrol(MonsterController monster, MonsterData data)
////////    {
////////        //Debug.LogWarning("PatrolAroundSpawnが呼ばれた");

////////        // 目標地点が設定されていなければ、最初に1つだけ抽選する（移動中はここに入らない）
////////        if (currentTarget == null)
////////        {
////////            Vector2 randomCircle = Random.insideUnitCircle * data.patrolActionRange;
////////            //Vector3 newTarget = monster.spawnPoint + new Vector3(Mathf.Round(randomCircle.x), 0, Mathf.Round(randomCircle.y));
////////            Vector3 newTarget = monster.spawnPoint + new Vector3(randomCircle.x, 0, randomCircle.y);

////////            currentTarget = newTarget;
////////            Debug.Log($"[PatrolAroundSpawn] {data.monsterName} → 新しい目標地点: {newTarget}");
////////        }

////////        // 到達判定
////////        float distance = Vector3.Distance(monster.transform.position, currentTarget.Value);
////////        if (distance < arrivalThreshold)
////////        {
////////            // 到達 → 一定時間待ってから新しい座標を抽選する
////////            waitTimer += Time.deltaTime;
////////            if (waitTimer >= waitDuration)
////////            {
////////                currentTarget = null;    // ここで初めて null にすることで「再抽選が許可される」
////////                waitTimer = 0f;
////////            }
////////            return;
////////        }

////////        // 目標地点に向かって移動（＝移動中は currentTarget が null でないので、再抽選されない！）
////////        Vector3 direction = (currentTarget.Value - monster.transform.position).normalized;
////////        monster.transform.position += direction * data.moveSpeed * Time.deltaTime;

////////        // 向きを進行方向に合わせる
////////        //if (direction != Vector3.zero)
////////        //{
////////        //    Quaternion lookRotation = Quaternion.LookRotation(direction);
////////        //    monster.transform.rotation = Quaternion.Slerp(monster.transform.rotation, lookRotation, 10f * Time.deltaTime);
////////        //}
////////    }

////////    // 定点往復（spawnPoint を中心に左右へ往復）
////////    private void FixedPointRoundTrip(MonsterController monster, MonsterData data)
////////    {
////////        // A/B の初期化（初回のみ）
////////        if (!fixedPointInitialized)
////////        {
////////            // 左右に patrolActionRange 分だけ離れた2点を設定
////////            float r = cachedData.patrolActionRange;
////////            pointA = monster.spawnPoint + new Vector3(-r, 0f, 0f);
////////            pointB = monster.spawnPoint + new Vector3(r, 0f, 0f);
////////            fixedPointInitialized = true;

////////            currentTarget = pointB; // まずはBへ
////////                                    // Debug.Log($"[FixedPointRoundTrip:init] A:{pointA} / B:{pointB}");
////////        }

////////        // 目標が未設定なら、現在の向きに応じてセット
////////        if (currentTarget == null)
////////        {
////////            currentTarget = goingToB ? pointB : pointA;
////////            // Debug.Log($"[FixedPointRoundTrip] 目標 {(goingToB ? "B" : "A")} を設定: {currentTarget.Value}");
////////        }

////////        // 到達判定（到達→少し待って反転）
////////        float distance = Vector3.Distance(monster.transform.position, currentTarget.Value);
////////        if (distance < arrivalThreshold)
////////        {
////////            waitTimer += Time.deltaTime;
////////            if (waitTimer >= waitDuration)
////////            {
////////                goingToB = !goingToB;  // A⇔B 切替
////////                currentTarget = null;  // 次フレームで新しい目標をセット
////////                waitTimer = 0f;
////////            }
////////            return;
////////        }

////////        // 目標へ移動
////////        Vector3 dir = (currentTarget.Value - monster.transform.position).normalized;
////////        monster.transform.position += dir * cachedData.moveSpeed * Time.deltaTime;

////////        // 進行方向へ回頭
////////        //if (dir != Vector3.zero)
////////        //{
////////        //    Quaternion look = Quaternion.LookRotation(dir);
////////        //    monster.transform.rotation = Quaternion.Slerp(monster.transform.rotation, look, 10f * Time.deltaTime);
////////        //}
////////    }

////////    // 円周巡回（spawnPoint を中心に patrolActionRange の円を周回）
////////    private void CircularTour(MonsterController monster, MonsterData data)
////////    {
////////        // 半径 r（ゼロ割り防止）
////////        float r = Mathf.Max(0.01f, data.patrolActionRange);

////////        // 初期化：現在位置→spawnPoint からの偏角を初期角度に
////////        if (!circleInitialized)
////////        {
////////            Vector3 fromCenter = monster.transform.position - monster.spawnPoint;
////////            // XZ平面の角度（原点基準）
////////            circleAngle = Mathf.Atan2(fromCenter.z, fromCenter.x);
////////            circleInitialized = true;
////////        }

////////        // 角速度 ω = v / r（周回速度が moveSpeed に一致）
////////        float omega = data.moveSpeed / r;

////////        // 角度更新（CCWに回る。CWにしたければ -omega）
////////        circleAngle += omega * Time.deltaTime;
////////        if (circleAngle > Mathf.PI * 2f) circleAngle -= Mathf.PI * 2f;

////////        // 目標円上位置
////////        Vector3 targetPos = monster.spawnPoint
////////                          + new Vector3(Mathf.Cos(circleAngle), 0f, Mathf.Sin(circleAngle)) * r;

////////        // 位置更新（目標点へスムーズに追従）
////////        monster.transform.position = Vector3.MoveTowards(
////////            monster.transform.position,
////////            targetPos,
////////            data.moveSpeed * Time.deltaTime
////////        );

////////        // 進行方向（円の接線方向）へ回頭
////////        //Vector3 tangent = new Vector3(-Mathf.Sin(circleAngle), 0f, Mathf.Cos(circleAngle)); // CCWの接線
////////        //if (tangent != Vector3.zero)
////////        //{
////////        //    Quaternion look = Quaternion.LookRotation(tangent);
////////        //    monster.transform.rotation = Quaternion.Slerp(monster.transform.rotation, look, 10f * Time.deltaTime);
////////        //}
////////    }
////////}