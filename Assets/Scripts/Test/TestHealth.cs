using UnityEngine;

/// テスト用のダメージ受け取りスクリプト
/// Monster や Core にアタッチして動作確認用に使う
[AddComponentMenu("Debug/TestHealth (for temporary use)")]
public class TestHealth : MonoBehaviour, IDamageable
{
    [Header("HP設定")]
    [SerializeField] private int maxHP = 100;   // 最大HP
    [SerializeField] private int currentHP;     // 現在HP（インスペクタ表示用）

    private void Awake()
    {
        // MonsterHealth がいる場合は競合を避けるため TestHealth を除去
        var mh = GetComponent<MonsterHealth>() ?? GetComponentInChildren<MonsterHealth>() ?? GetComponentInParent<MonsterHealth>();
        if (mh != null)
        {
            Debug.LogWarning($"[TestHealth] MonsterHealth が存在するため TestHealth を削除します: {name}");
            Destroy(this);
            return;
        }

        currentHP = maxHP;
    }

    /// ダメージを受け取る
    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        Debug.Log($"{gameObject.name} が {damage} ダメージを受けた！ 残りHP: {currentHP}");

        if (currentHP <= 0)
        {
            Die();
        }
    }

    /// オブジェクト破壊処理
    private void Die()
    {
        Debug.Log($"{gameObject.name} は倒れた！");
        Destroy(gameObject);
    }

    // ===== IDamageable 実装 =====
    public int GetCurrentHealth() => currentHP;
    public int GetMaxHealth() => maxHP;

    /// デバッグ用：右クリックでHPをリセットできるように
    [ContextMenu("Reset HP")]
    private void ResetHP()
    {
        currentHP = maxHP;
    }
}


//-------------------------モード無し
//using UnityEngine;
//
///// テスト用のダメージ受け取りスクリプト
///// Monster や Core にアタッチして動作確認用に使う
//public class TestHealth : MonoBehaviour, IDamageable
//{
//    [Header("HP設定")]
//    [SerializeField] private int maxHP = 100;   // 最大HP
//    [SerializeField] private int currentHP;     // 現在HP（インスペクタ表示用）
//
//    private void Awake()
//    {
//        currentHP = maxHP;
//    }
//
//    /// ダメージを受け取る
//    public void TakeDamage(int damage)
//    {
//        currentHP -= damage;
//        Debug.Log($"{gameObject.name} が {damage} ダメージを受けた！ 残りHP: {currentHP}");
//
//        if (currentHP <= 0)
//        {
//            Die();
//        }
//    }
//
//    /// オブジェクト破壊処理
//    private void Die()
//    {
//        Debug.Log($"{gameObject.name} は倒れた！");
//        Destroy(gameObject);
//    }
//
//    /// デバッグ用：右クリックでHPをリセットできるように
//    [ContextMenu("Reset HP")]
//    private void ResetHP()
//    {
//        currentHP = maxHP;
//    }
//}
