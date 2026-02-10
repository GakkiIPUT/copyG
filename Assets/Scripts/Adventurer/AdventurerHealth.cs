using UnityEngine;

public class AdventurerHealth : MonoBehaviour
{
    [Header("冒険者識別情報")]
    public string adventurerName;
    public AdventurerDatabase adventurerDatabase;

    private AdventurerData data;

    private int maxHP;
    private int currentHP;
    private int rewardDP;

    [Header("現在ステータス（表示用）")]
    [SerializeField]
    private int inspectorCurrentHP;

    public bool IsDead => currentHP <= 0;

    void Start()
    {
        data = adventurerDatabase.GetDataByName(adventurerName);

        if (data == null)
        {
            Debug.LogWarning($"[AdventurerHealth] {adventurerName} のデータが見つかりません");
            maxHP = 10;
            rewardDP = 0;
        }
        else
        {
            maxHP = data.maxHP;
            rewardDP = data.rewardDP;
        }

        currentHP = maxHP;

        Debug.Log($"[AdventurerHealth] {adventurerName} 初期化: HP={currentHP}/{maxHP}, DP報酬={rewardDP}");
    }

    void Update()
    {
        inspectorCurrentHP = currentHP;
    }

    // ★★★ 追加：現在のHPを返す関数（Controllerが使う） ★★★
    public float GetHPPercent()
    {
        if (maxHP <= 0) return 0f;
        return (float)currentHP / maxHP;
    }

    public int GetCurrentHP()
    {
        return currentHP;
    }

    // ダメージ処理
    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        currentHP -= damage;
        Debug.Log($"[Adventurer] {adventurerName} ダメージ: -{damage} / 残HP: {currentHP}");

        if (currentHP <= 0)
        {
            Die();
        }
    }

    // 回復
    public void Heal(int amount)
    {
        if (IsDead) return;

        int beforeHP = currentHP;
        currentHP = Mathf.Min(currentHP + amount, maxHP);//上限有り
        //currentHP += amount;//上限なし

        Debug.Log($"[Healer] {adventurerName} 回復: +{amount} → {beforeHP}→{currentHP}");
    }

    private void Die()
    {
        Debug.Log($"[Adventurer] {adventurerName} 撃破 → DP +{rewardDP}");

        if (DPManager.Instance != null)
        {
            DPManager.Instance.AddDP(rewardDP);
        }
        else
        {
            Debug.LogWarning("[AdventurerHealth] DPManager.Instance が null");
        }

        if (data != null && data.deathEffectType == AdventurerDeathEffectType.Explosion)
        {
            TriggerExplosionEffect();
        }

        Destroy(gameObject);
    }

    private void TriggerExplosionEffect()
    {
        float radius = data.explosionRadius;
        int dmg = data.explosionDamage;

        Debug.Log($"[Explosion] {adventurerName} が爆発！ 範囲: {radius}, ダメージ: {dmg}");

        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider col in hits)
        {
            IDamageable target = col.GetComponent<IDamageable>();
            if (target != null)
            {
                target.TakeDamage(dmg);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (data != null && data.deathEffectType == AdventurerDeathEffectType.Explosion)
        {
            Gizmos.color = new Color(1f, 0.3f, 0f, 0.4f);
            Gizmos.DrawSphere(transform.position, data.explosionRadius);
        }
    }
}



//HPをAttackStateに渡していない
//using UnityEngine;

//public class AdventurerHealth : MonoBehaviour
//{
//    [Header("冒険者識別情報")]
//    public string adventurerName;
//    public AdventurerDatabase adventurerDatabase;

//    private AdventurerData data;

//    private int maxHP;
//    private int currentHP;
//    private int rewardDP;

//    [Header("現在ステータス（表示用）")]
//    [SerializeField]
//    private int inspectorCurrentHP;

//    public bool IsDead => currentHP <= 0;

//    void Start()
//    {
//        data = adventurerDatabase.GetDataByName(adventurerName);

//        if (data == null)
//        {
//            Debug.LogWarning($"[AdventurerHealth] {adventurerName} のデータが見つかりません");
//            maxHP = 10;
//            rewardDP = 0;
//        }
//        else
//        {
//            maxHP = data.maxHP;
//            rewardDP = data.rewardDP;
//        }

//        currentHP = maxHP;

//        Debug.Log($"[AdventurerHealth] {adventurerName} 初期化: HP={currentHP}/{maxHP}, DP報酬={rewardDP}");
//    }

//    void Update()
//    {
//        inspectorCurrentHP = currentHP;
//    }

//    // ★★★ 追加：現在のHPを返す関数（Controllerが使う） ★★★
//    public int GetCurrentHP()
//    {
//        return currentHP;
//    }

//    // ダメージ処理
//    public void TakeDamage(int damage)
//    {
//        if (IsDead) return;

//        currentHP -= damage;
//        Debug.Log($"[Adventurer] {adventurerName} ダメージ: -{damage} / 残HP: {currentHP}");

//        if (currentHP <= 0)
//        {
//            Die();
//        }
//    }

//    // 回復
//    public void Heal(int amount)
//    {
//        if (IsDead) return;

//        int beforeHP = currentHP;
//        currentHP = Mathf.Min(currentHP + amount, maxHP);

//        Debug.Log($"[Healer] {adventurerName} 回復: +{amount} → {beforeHP}→{currentHP}");
//    }

//    private void Die()
//    {
//        Debug.Log($"[Adventurer] {adventurerName} 撃破 → DP +{rewardDP}");

//        if (DPManager.Instance != null)
//        {
//            DPManager.Instance.AddDP(rewardDP);
//        }
//        else
//        {
//            Debug.LogWarning("[AdventurerHealth] DPManager.Instance が null");
//        }

//        if (data != null && data.deathEffectType == AdventurerDeathEffectType.Explosion)
//        {
//            TriggerExplosionEffect();
//        }

//        Destroy(gameObject);
//    }

//    private void TriggerExplosionEffect()
//    {
//        float radius = data.explosionRadius;
//        int dmg = data.explosionDamage;

//        Debug.Log($"[Explosion] {adventurerName} が爆発！ 範囲: {radius}, ダメージ: {dmg}");

//        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

//        foreach (Collider col in hits)
//        {
//            IDamageable target = col.GetComponent<IDamageable>();
//            if (target != null)
//            {
//                target.TakeDamage(dmg);
//            }
//        }
//    }

//    private void OnDrawGizmosSelected()
//    {
//        if (data != null && data.deathEffectType == AdventurerDeathEffectType.Explosion)
//        {
//            Gizmos.color = new Color(1f, 0.3f, 0f, 0.4f);
//            Gizmos.DrawSphere(transform.position, data.explosionRadius);
//        }
//    }
//}



//現在HPをcontrollerに渡さない--------------------
//using UnityEngine;


//public class AdventurerHealth : MonoBehaviour
//{
//    [Header("冒険者識別情報")]
//    public string adventurerName;             // このオブジェクトの名前
//    public AdventurerDatabase adventurerDatabase; // データベース参照

//    private AdventurerData data;              // 個別データ

//    private int maxHP;
//    private int currentHP;
//    private int rewardDP;                      // DP報酬

//    [Header("現在ステータス（表示用）")]
//    [SerializeField] // カスタム属性（後述）
//    private int inspectorCurrentHP; // インスペクタ表示専用HP

//    public bool IsDead => currentHP <= 0;

//    void Start()
//    {
//        // データベースから名前で取得
//        data = adventurerDatabase.GetDataByName(adventurerName);

//        if (data == null)
//        {
//            Debug.LogWarning($"[AdventurerHealth] {adventurerName} のデータが見つかりません");
//            maxHP = 10;
//            rewardDP = 0;
//        }
//        else
//        {
//            maxHP = data.maxHP;
//            rewardDP = data.rewardDP;
//        }

//        currentHP = maxHP;

//        Debug.Log($"[AdventurerHealth] {adventurerName} 初期化: HP={currentHP}/{maxHP}, DP報酬={rewardDP}");
//    }

//    void Update()
//    { // Inspector 表示用に同期
//      inspectorCurrentHP = currentHP; 
//    }

//    // ダメージ処理
//    public void TakeDamage(int damage)
//    {
//        if (IsDead) return;

//        currentHP -= damage;
//        Debug.Log($"[Adventurer] {adventurerName} ダメージ: -{damage} / 残HP: {currentHP}");

//        if (currentHP <= 0)
//        {
//            Die();
//        }
//    }

//    // 回復
//    public void Heal(int amount) { 

//        if (IsDead) return; 

//        int beforeHP = currentHP; 
//        currentHP = Mathf.Min(currentHP + amount, maxHP); 
//        Debug.Log($"[Healer] {adventurerName} 回復: +{amount} → {beforeHP}→{currentHP}");
//    }

//    // 死亡処理
//    private void Die()
//    {
//        Debug.Log($"[Adventurer] {adventurerName} 撃破 → DP +{rewardDP}");

//        // DP加算
//        if (DPManager.Instance != null)
//        {
//            DPManager.Instance.AddDP(rewardDP);
//        }
//        else
//        {
//            Debug.LogWarning("[AdventurerHealth] DPManager.Instance が null");
//        }

//        // 死亡時効果
//        if (data != null && data.deathEffectType == AdventurerDeathEffectType.Explosion)
//        {
//            TriggerExplosionEffect();
//        }

//        // オブジェクト破壊
//        Destroy(gameObject);
//    }

//    // 死亡時爆発効果
//    private void TriggerExplosionEffect()
//    {
//        float radius = data.explosionRadius;
//        int dmg = data.explosionDamage;

//        Debug.Log($"[Explosion] {adventurerName} が爆発！ 範囲: {radius}, ダメージ: {dmg}");

//        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

//        foreach (Collider col in hits)
//        {
//            IDamageable target = col.GetComponent<IDamageable>();
//            if (target != null)
//            {
//                target.TakeDamage(dmg);
//            }
//        }
//    }

//    // Editor 上で爆発範囲可視化
//    private void OnDrawGizmosSelected()
//    {
//        if (data != null && data.deathEffectType == AdventurerDeathEffectType.Explosion)
//        {
//            Gizmos.color = new Color(1f, 0.3f, 0f, 0.4f);
//            Gizmos.DrawSphere(transform.position, data.explosionRadius);
//        }
//    }
//}

//回復無し---------------------
//using UnityEngine;


//public class AdventurerHealth : MonoBehaviour
//{
//    [Header("冒険者識別情報")]
//    public string adventurerName;             // このオブジェクトの名前
//    public AdventurerDatabase adventurerDatabase; // データベース参照

//    private AdventurerData data;              // 個別データ

//    private int maxHP;
//    private int currentHP;
//    private int rewardDP;                      // DP報酬

//    public bool IsDead => currentHP <= 0;

//    void Start()
//    {
//        // データベースから名前で取得
//        data = adventurerDatabase.GetDataByName(adventurerName);

//        if (data == null)
//        {
//            Debug.LogWarning($"[AdventurerHealth] {adventurerName} のデータが見つかりません");
//            maxHP = 10;
//            rewardDP = 0;
//        }
//        else
//        {
//            maxHP = data.maxHP;
//            rewardDP = data.rewardDP;
//        }

//        currentHP = maxHP;

//        Debug.Log($"[AdventurerHealth] {adventurerName} 初期化: HP={currentHP}/{maxHP}, DP報酬={rewardDP}");
//    }

//    // ダメージ処理
//    public void TakeDamage(int damage)
//    {
//        if (IsDead) return;

//        currentHP -= damage;
//        Debug.Log($"[Adventurer] {adventurerName} ダメージ: -{damage} / 残HP: {currentHP}");

//        if (currentHP <= 0)
//        {
//            Die();
//        }
//    }


//    // 死亡処理
//    private void Die()
//    {
//        Debug.Log($"[Adventurer] {adventurerName} 撃破 → DP +{rewardDP}");

//        // DP加算
//        if (DPManager.Instance != null)
//        {
//            DPManager.Instance.AddDP(rewardDP);
//        }
//        else
//        {
//            Debug.LogWarning("[AdventurerHealth] DPManager.Instance が null");
//        }

//        // 死亡時効果
//        if (data != null && data.deathEffectType == AdventurerDeathEffectType.Explosion)
//        {
//            TriggerExplosionEffect();
//        }

//        // オブジェクト破壊
//        Destroy(gameObject);
//    }

//    // 死亡時爆発効果
//    private void TriggerExplosionEffect()
//    {
//        float radius = data.explosionRadius;
//        int dmg = data.explosionDamage;

//        Debug.Log($"[Explosion] {adventurerName} が爆発！ 範囲: {radius}, ダメージ: {dmg}");

//        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

//        foreach (Collider col in hits)
//        {
//            IDamageable target = col.GetComponent<IDamageable>();
//            if (target != null)
//            {
//                target.TakeDamage(dmg);
//            }
//        }
//    }

//    // Editor 上で爆発範囲可視化
//    private void OnDrawGizmosSelected()
//    {
//        if (data != null && data.deathEffectType == AdventurerDeathEffectType.Explosion)
//        {
//            Gizmos.color = new Color(1f, 0.3f, 0f, 0.4f);
//            Gizmos.DrawSphere(transform.position, data.explosionRadius);
//        }
//    }
//}


//死亡時効果---------------------------------
//using UnityEngine;

//public class AdventurerHealth : MonoBehaviour
//{
//    [Header("冒険者の識別情報")]
//    public string adventurerName;
//    public AdventurerDatabase adventurerDatabase;

//    private int maxHP;
//    private int currentHP;
//    private int rewardDP;      // DP報酬（データベースから取得）

//    public bool IsDead => currentHP <= 0;

//    void Start()
//    {
//        // 名前からデータ取得
//        AdventurerData data = adventurerDatabase.GetDataByName(adventurerName);
//        if (data == null)
//        {
//            Debug.LogWarning($"[AdventurerHealth] {adventurerName} のデータが見つかりません");
//            maxHP = 10;
//            rewardDP = 0;
//        }
//        else
//        {
//            maxHP = data.maxHP;
//            rewardDP = data.rewardDP;
//        }

//        currentHP = maxHP;

//        Debug.Log($"[AdventurerHealth] {adventurerName} 初期化: HP={currentHP}/{maxHP}, DP報酬={rewardDP}");
//    }

//    public void TakeDamage(int damage)
//    {
//        if (IsDead) return;

//        currentHP -= damage;
//        Debug.Log($"[Adventurer] {adventurerName} ダメージ: -{damage} / 残HP: {currentHP}");

//        if (currentHP <= 0)
//        {
//            Die();
//        }
//    }

//    private void Die()
//    {
//        Debug.Log($"[Adventurer] {adventurerName} 撃破 → DP +{rewardDP}");

//        // シングルトン経由で DP を加算
//        if (DPManager.Instance != null)
//        {
//            DPManager.Instance.AddDP(rewardDP);
//        }
//        else
//        {
//            Debug.LogWarning("[AdventurerHealth] DPManager.Instance が null");
//        }

//        Destroy(gameObject);
//    }
//}


//FindObjectOfType<DPManager>無し--------------
////DatabaseからDP取得
//using UnityEngine;

//public class AdventurerHealth : MonoBehaviour
//{
//    [Header("冒険者の識別情報")]
//    public string adventurerName;
//    public AdventurerDatabase adventurerDatabase;

//    private int maxHP;
//    private int currentHP;
//    private int rewardDP;      // ← データから取得した DP 報酬

//    public bool IsDead => currentHP <= 0;

//    void Start()
//    {
//        // 名前からデータを取得
//        AdventurerData data = adventurerDatabase.GetDataByName(adventurerName);
//        if (data == null)
//        {
//            Debug.LogWarning($"[AdventurerHealth] {adventurerName} のデータが見つかりません");
//            maxHP = 10;
//            rewardDP = 0;
//        }
//        else
//        {
//            maxHP = data.maxHP;
//            rewardDP = data.rewardDP;   // ← DP 報酬を保存！
//        }

//        currentHP = maxHP;

//        Debug.Log($"[AdventurerHealth] {adventurerName} 初期化: HP={currentHP}/{maxHP}, DP報酬={rewardDP}");
//    }

//    public void TakeDamage(int damage)
//    {
//        if (IsDead) return;

//        currentHP -= damage;
//        Debug.Log($"[Adventurer] {adventurerName} ダメージ: -{damage} / 残HP: {currentHP}");

//        if (currentHP <= 0)
//        {
//            Die();
//        }
//    }

//    private void Die()
//    {
//        Debug.Log($"[Adventurer] {adventurerName} 撃破 → DP +{rewardDP}");

//        // DPManager に rewardDP を加算
//        var dpManager = FindObjectOfType<DPManager>();
//        if (dpManager != null)
//        {
//            dpManager.AddDP(rewardDP);  
//        }
//        else
//        {
//            Debug.LogWarning("[AdventurerHealth] DPManager が見つかりません");
//        }

//        Destroy(gameObject);
//    }
//}


//-------------------------
//using UnityEngine;

//public class AdventurerHealth : MonoBehaviour
//{
//    //仮HP
//    public int currentHP = 10;

//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }

//    public void TakeDamage(int damage)
//    {
//        currentHP -= damage;
//        Debug.Log($"[Adventurer] ダメージを受けた: -{damage} / 残HP: {currentHP}");

//        if (currentHP <= 0)
//        {
//            Die();
//        }
//    }

//    private void Die()
//    {
//        Debug.Log("[Adventurer] 撃破されました");
//        Destroy(gameObject); // 仮の処理
//    }
//}


//DP直
//using UnityEngine;

//public class AdventurerHealth : MonoBehaviour
//{
//    [Header("冒険者の識別情報")]
//    public string adventurerName;                // この冒険者の名前
//    public AdventurerDatabase adventurerDatabase; // データベース参照

//    private int maxHP;
//    private int currentHP;
//    public bool IsDead => currentHP <= 0;

//    void Start()
//    {
//        // 名前からデータを取得
//        AdventurerData data = adventurerDatabase.GetDataByName(adventurerName);
//        if (data == null)
//        {
//            Debug.LogWarning($"[AdventurerHealth] {adventurerName} のデータが見つかりません");
//            maxHP = 10; // デフォルト値
//        }
//        else
//        {
//            maxHP = data.maxHP;
//        }

//        currentHP = maxHP;
//        Debug.Log($"[AdventurerHealth] {adventurerName} の初期化: HP={currentHP}/{maxHP}");
//    }

//    public void TakeDamage(int damage)
//    {
//        if (IsDead) return;

//        currentHP -= damage;
//        Debug.Log($"[Adventurer] {adventurerName} がダメージを受けた: -{damage} / 残HP: {currentHP}");

//        if (currentHP <= 0)
//        {
//            Die();
//        }
//    }

//    private void Die()
//    {
//        Debug.Log($"[Adventurer] {adventurerName} 撃破");

//        // DPを直接 +10
//        var dpManager = FindObjectOfType<DPManager>();
//        if (dpManager != null)
//        {
//            dpManager.AddDP(10); // ← ここで+10（上限クランプ＆UI更新もOK）
//        }
//        else
//        {
//            Debug.LogWarning("[DPManager] DPManager が見つかりません。DP加算失敗。");
//        }

//        Destroy(gameObject); // 仮の死亡処理
//    }
//}