using UnityEngine;
using UnityEngine.AI;

public class AdventurerChaseState : AdventurerBaseState
{
    private float repathInterval = 0.2f;
    private float repathTimer = 0f;
    private float navMeshSampleMaxDistance = 2.0f;

    public override void Execute(AdventurerController adventurer)
    {
        if (adventurer.adventurerData == null || adventurer.target == null)
            return;

        if (adventurer.agent == null)
        {
            InitializeAgent(adventurer);
        }

        UpdateChase(adventurer);
    }

    private void InitializeAgent(AdventurerController adventurer)
    {
        var data = adventurer.adventurerData;

        var agent = adventurer.GetComponent<NavMeshAgent>();
        if (agent == null)
        {
            agent = adventurer.gameObject.AddComponent<NavMeshAgent>();
        }

        agent.updateRotation = false;
        agent.updateUpAxis = false;

        // ★ 初期速度は currentMoveSpeed を使用
        agent.speed = adventurer.currentMoveSpeed;

        agent.stoppingDistance = Mathf.Max(0.5f, data.attackRange);
        agent.acceleration = 999f;
        agent.autoBraking = false;

        adventurer.agent = agent;
    }

    private void UpdateChase(AdventurerController adventurer)
    {
        if (adventurer.agent == null) return;

        repathTimer += Time.deltaTime;

        if (repathTimer >= repathInterval)
        {
            Vector3 targetPos = adventurer.target.position;
            NavMeshHit hit;

            if (NavMesh.SamplePosition(targetPos, out hit, navMeshSampleMaxDistance, NavMesh.AllAreas))
            {
                adventurer.agent.SetDestination(hit.position);
            }
            else
            {
                adventurer.agent.SetDestination(adventurer.transform.position);
            }

            repathTimer = 0f;
        }

        // 進行方向に回転
        if (adventurer.agent.velocity.sqrMagnitude > 0.01f)
        {
            Vector3 dir = adventurer.agent.velocity.normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            adventurer.transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }
}





//移動数値反映されない-----------------
//using UnityEngine;
//using UnityEngine.AI;

//public class AdventurerChaseState : AdventurerBaseState
//{
//    private float repathInterval = 0.2f;
//    private float repathTimer = 0f;
//    private float navMeshSampleMaxDistance = 2.0f;

//    public override void Execute(AdventurerController adventurer)
//    {
//        if (adventurer.adventurerData == null || adventurer.target == null)
//            return;

//        if (adventurer.agent == null)
//        {
//            InitializeAgent(adventurer);
//        }

//        UpdateChase(adventurer);
//    }

//    private void InitializeAgent(AdventurerController adventurer)
//    {
//        var data = adventurer.adventurerData;

//        var agent = adventurer.GetComponent<NavMeshAgent>();
//        if (agent == null)
//        {
//            agent = adventurer.gameObject.AddComponent<NavMeshAgent>();
//        }

//        agent.updateRotation = false;  // 回転は自前制御
//        agent.updateUpAxis = false;    // 2Dなので上方向は無視
//        //agent.speed = data.moveSpeed;  //ScriptableObjectから
//        agent.speed = adventurer.currentMoveSpeed;
//        agent.stoppingDistance = Mathf.Max(0.5f, data.attackRange);
//        agent.acceleration = 999f;
//        agent.autoBraking = false;

//        adventurer.agent = agent;
//    }

//    private void UpdateChase(AdventurerController adventurer)
//    {
//        if (adventurer.agent == null) return;

//        repathTimer += Time.deltaTime;

//        if (repathTimer >= repathInterval)
//        {
//            Vector3 targetPos = adventurer.target.position;
//            NavMeshHit hit;

//            if (NavMesh.SamplePosition(targetPos, out hit, navMeshSampleMaxDistance, NavMesh.AllAreas))
//            {
//                adventurer.agent.SetDestination(hit.position);
//            }
//            else
//            {
//                adventurer.agent.SetDestination(adventurer.transform.position);
//            }

//            repathTimer = 0f;
//        }

//        // 進行方向に回転（2D化：Z軸回転）
//        if (adventurer.agent.velocity.sqrMagnitude > 0.01f)
//        {
//            Vector3 dir = adventurer.agent.velocity.normalized;
//            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
//            adventurer.transform.rotation = Quaternion.Euler(0, 0, angle);
//        }
//    }
//}


//-----------------------2D用じゃない
//using UnityEngine;
//using UnityEngine.AI;

//public class AdventurerChaseState : AdventurerBaseState
//{
//    private float repathInterval = 0.2f; // 経路更新間隔（秒）
//    private float repathTimer = 0f;
//    private float navMeshSampleMaxDistance = 2.0f; // NavMesh補正距離

//    public override void Execute(AdventurerController adventurer)
//    {
//        if (adventurer.adventurerData == null || adventurer.target == null)
//            return;

//        if (adventurer.agent == null)
//        {
//            InitializeAgent(adventurer);
//        }

//        UpdateChase(adventurer);
//    }

//    private void InitializeAgent(AdventurerController adventurer)
//    {
//        var data = adventurer.adventurerData;

//        var agent = adventurer.GetComponent<NavMeshAgent>();
//        if (agent == null)
//        {
//            agent = adventurer.gameObject.AddComponent<NavMeshAgent>();
//        }

//        agent.speed = data.moveSpeed;
//        agent.stoppingDistance = Mathf.Max(0.5f, data.attackRange);
//        agent.acceleration = 999f;
//        agent.autoBraking = false;
//        agent.angularSpeed = 999f;

//        adventurer.agent = agent;
//    }

//    private void UpdateChase(AdventurerController adventurer)
//    {
//        if (adventurer.agent == null) return;

//        repathTimer += Time.deltaTime;

//        if (repathTimer >= repathInterval)
//        {
//            Vector3 targetPos = adventurer.target.position;
//            NavMeshHit hit;

//            if (NavMesh.SamplePosition(targetPos, out hit, navMeshSampleMaxDistance, NavMesh.AllAreas))
//            {
//                adventurer.agent.SetDestination(hit.position);
//            }
//            else
//            {
//                adventurer.agent.SetDestination(adventurer.transform.position);
//            }

//            repathTimer = 0f;
//        }
//    }
//}


//-------------------------------------
//using UnityEngine.AI;
//using UnityEngine;

//public class AdventurerChaseState : AdventurerBaseState
//{
//    private float repathInterval = 0.2f;
//    private float repathTimer = 0f;
//    private float navMeshSampleMaxDistance = 2.0f;

//    public override void Execute(AdventurerController adventurer)
//    {
//        if (adventurer.adventurerData == null || adventurer.target == null) return;

//        if (adventurer.agent == null)
//        {
//            InitializeAgent(adventurer);
//        }

//        UpdateChase(adventurer);
//    }

//    private void InitializeAgent(AdventurerController adventurer)
//    {
//        var data = adventurer.adventurerData;
//        var agent = adventurer.GetComponent<NavMeshAgent>();
//        if (agent == null) agent = adventurer.gameObject.AddComponent<NavMeshAgent>();

//        agent.speed = data.moveSpeed;
//        agent.stoppingDistance = Mathf.Max(0.5f, data.attackRange - 0.1f);
//        agent.acceleration = 999f;
//        agent.autoBraking = false;
//        agent.angularSpeed = 999f;

//        adventurer.agent = agent;
//    }

//    private void UpdateChase(AdventurerController adventurer)
//    {
//        if (adventurer.agent == null) return;

//        repathTimer += Time.deltaTime;
//        if (repathTimer >= repathInterval)
//        {
//            Vector3 targetPos = adventurer.target.position;
//            NavMeshHit hit;
//            if (NavMesh.SamplePosition(targetPos, out hit, navMeshSampleMaxDistance, NavMesh.AllAreas))
//            {
//                adventurer.agent.SetDestination(hit.position);
//            }
//            else
//            {
//                // NavMesh上で見つからなくても直接目標位置に設定
//                adventurer.agent.SetDestination(targetPos);
//            }

//            repathTimer = 0f;
//        }
//    }
//}

///--------------------------------
//using UnityEngine;
//using UnityEngine.AI;

//public class AdventurerChaseState : AdventurerBaseState
//{
//    private float repathInterval = 0.2f; // 経路更新間隔（秒）
//    private float repathTimer = 0f;
//    private float navMeshSampleMaxDistance = 2.0f; // NavMesh補正距離

//    public override void Execute(AdventurerController adventurer)
//    {
//        if (adventurer.adventurerData == null || adventurer.target == null)
//            return;

//        if (adventurer.agent == null)
//        {
//            InitializeAgent(adventurer);
//        }

//        UpdateChase(adventurer);
//    }

//    private void InitializeAgent(AdventurerController adventurer)
//    {
//        var data = adventurer.adventurerData;

//        var agent = adventurer.GetComponent<NavMeshAgent>();
//        if (agent == null)
//            agent = adventurer.gameObject.AddComponent<NavMeshAgent>();

//        agent.speed = data.moveSpeed;
//        agent.stoppingDistance = Mathf.Max(0.5f, data.attackRange);
//        agent.acceleration = 999f;
//        agent.autoBraking = false;
//        agent.angularSpeed = 999f;

//        adventurer.agent = agent;
//    }

//    private void UpdateChase(AdventurerController adventurer)
//    {
//        if (adventurer.agent == null) return;

//        repathTimer += Time.deltaTime;
//        if (repathTimer >= repathInterval)
//        {
//            Vector3 targetPos = adventurer.target.position;
//            NavMeshHit hit;
//            if (NavMesh.SamplePosition(targetPos, out hit, navMeshSampleMaxDistance, NavMesh.AllAreas))
//            {
//                adventurer.agent.SetDestination(hit.position);
//            }
//            else
//            {
//                adventurer.agent.SetDestination(adventurer.transform.position);
//            }

//            repathTimer = 0f;
//        }
//    }
//}

//-----------------------------------★
//using UnityEngine;
//using UnityEngine.AI;

//public class AdventurerChaseState : AdventurerBaseState
//{
//    private float repathInterval = 0.2f; // 経路更新間隔（秒）少し短めにして反応性を上げる
//    private float repathTimer = 0f;
//    private float navMeshSampleMaxDistance = 2.0f; // NavMesh補正距離

//    public override void Execute(AdventurerController adventurer)
//    {
//        // データやターゲットが無効なら処理しない
//        if (adventurer.adventurerData == null || adventurer.target == null)
//            return;

//        // NavMeshAgentが未設定なら初期化
//        if (adventurer.agent == null)
//        {
//            InitializeAgent(adventurer);
//        }

//        // ターゲットへ追跡
//        UpdateChase(adventurer);
//    }

//    /// NavMeshAgent の初期化
//    private void InitializeAgent(AdventurerController adventurer)
//    {
//        var data = adventurer.adventurerData;

//        var agent = adventurer.GetComponent<NavMeshAgent>();
//        if (agent == null)
//        {
//            agent = adventurer.gameObject.AddComponent<NavMeshAgent>();
//        }

//        agent.speed = data.moveSpeed;
//        agent.stoppingDistance = Mathf.Max(0.5f, data.attackRange); // 最低0.5mは止まらない
//        agent.acceleration = 999f;
//        agent.autoBraking = false; // 追跡時に減速しない
//        agent.angularSpeed = 999f; // 即座に方向転換できるようにする

//        adventurer.agent = agent;
//    }

//    /// ターゲットに向かって経路を更新（NavMesh Surfaceに対応）
//    private void UpdateChase(AdventurerController adventurer)
//    {
//        if (adventurer.agent == null) return;

//        repathTimer += Time.deltaTime;

//        if (repathTimer >= repathInterval)
//        {
//            // NavMesh上の有効な位置を取得
//            Vector3 targetPos = adventurer.target.position;
//            NavMeshHit hit;

//            // NavMesh上の近い地点にスナップ
//            if (NavMesh.SamplePosition(targetPos, out hit, navMeshSampleMaxDistance, NavMesh.AllAreas))
//            {
//                adventurer.agent.SetDestination(hit.position);
//            }
//            else
//            {
//                // NavMesh上に見つからなかった場合は現在位置を目的地にして止める
//                adventurer.agent.SetDestination(adventurer.transform.position);
//            }

//            repathTimer = 0f;
//        }
//    }
//}


//---------------------------------変な方向に進む
//using UnityEngine;
//using UnityEngine.AI;

//public class AdventurerChaseState : AdventurerBaseState
//{
//    private float repathInterval = 0.5f; // 経路更新間隔（秒）
//    private float repathTimer = 0f;

//    public override void Execute(AdventurerController adventurer)
//    {
//        // データやターゲットが無効なら処理しない
//        if (adventurer.adventurerData == null || adventurer.target == null)
//            return;

//        // NavMeshAgent が未設定なら初期化
//        if (adventurer.agent == null)
//        {
//            InitializeAgent(adventurer);
//        }

//        // ターゲットに向けて移動処理
//        UpdateChase(adventurer);
//    }

//    /// NavMeshAgent の初期化
//    private void InitializeAgent(AdventurerController adventurer)
//    {
//        var data = adventurer.adventurerData;

//        var agent = adventurer.GetComponent<NavMeshAgent>();
//        if (agent == null)
//        {
//            agent = adventurer.gameObject.AddComponent<NavMeshAgent>();
//        }

//        agent.speed = data.moveSpeed;
//        agent.stoppingDistance = data.attackRange;
//        agent.acceleration = 999f; // 即応性向上
//        agent.autoBraking = true;

//        adventurer.agent = agent;
//    }

//    /// ターゲットに向かって経路を更新
//    private void UpdateChase(AdventurerController adventurer)
//    {
//        if (adventurer.agent == null) return;

//        repathTimer += Time.deltaTime;

//        // 一定間隔で目的地更新
//        if (repathTimer >= repathInterval)
//        {
//            adventurer.agent.SetDestination(adventurer.target.position);
//            repathTimer = 0f;
//        }
//    }
//}

//------------------------------------------------
//using UnityEngine;
//using UnityEngine.AI;

//public class AdventurerChaseState : AdventurerBaseState
//{
//    private float repathInterval = 0.5f; // 経路更新間隔
//    private float repathTimer = 0f;

//    public override void Execute(AdventurerController adventurer)
//    {
//        var data = adventurer.adventurerData;
//        if (data == null || adventurer.target == null) return;

//        // NavMeshAgent 初期化
//        if (adventurer.agent == null)
//        {
//            var agent = adventurer.GetComponent<NavMeshAgent>() ?? adventurer.gameObject.AddComponent<NavMeshAgent>();
//            agent.speed = data.moveSpeed;
//            agent.stoppingDistance = data.attackRange;
//            adventurer.agent = agent;
//        }

//        // 一定間隔で目的地を再設定
//        repathTimer += Time.deltaTime;
//        if (repathTimer >= repathInterval)
//        {
//            adventurer.agent.SetDestination(adventurer.target.position);
//            repathTimer = 0f;
//        }
//    }
//}
