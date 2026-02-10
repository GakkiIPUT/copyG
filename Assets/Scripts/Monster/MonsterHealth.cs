using UnityEngine;
using System;

public class MonsterHealth : MonoBehaviour, IDamageable
{
    public int MaxHP { get; private set; }
    public int CurrentHP { get; private set; }
    public bool IsDead => CurrentHP <= 0;

    public event Action<int, int> OnDamaged; // (damage, currentHp)
    public event Action OnDead;

    public void Initialize(int maxHp)
    {
        MaxHP = Mathf.Max(1, maxHp);
        CurrentHP = MaxHP;
    }

    void Updata()
    {
        Debug.LogWarning(CurrentHP);
    }

    // ===== IDamageable 実装 =====
    public void TakeDamage(int amount)
    {
        if (IsDead) return;
        CurrentHP = Mathf.Max(0, CurrentHP - Mathf.Max(0, amount));
        //Debug.Log($"{gameObject.name} が {amount} ダメージを受けた！ 残りHP: {CurrentHP}");

        OnDamaged?.Invoke(amount, CurrentHP);
        if (CurrentHP <= 0) Die();
    }

    public int GetCurrentHealth() => CurrentHP;
    public int GetMaxHealth() => MaxHP;

    public void Heal(int amount)
    {
        if (IsDead) return;
        CurrentHP = Mathf.Min(MaxHP, CurrentHP + Mathf.Max(0, amount));
    }

    private void Die()
    {
        if (!IsDead) return;
        Debug.Log($"{gameObject.name} は倒れた！");
        OnDead?.Invoke();

        Destroy(gameObject); // 必要なら有効化
    }
}




//------------------------IDamageable インターフェイス実装前
//using UnityEngine;
//using System;

//public class MonsterHealth : MonoBehaviour
//{
//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }

//    public int MaxHP { get; private set; }
//    public int CurrentHP { get; private set; }
//    //public int CurrentHP;
//    public bool IsDead => CurrentHP <= 0;

//    public event Action<int, int> OnDamaged; // (damage, currentHp)
//    public event Action OnDead;

//    public void Initialize(int maxHp)
//    {
//        MaxHP = Mathf.Max(1, maxHp);
//        CurrentHP = MaxHP;
//    }

//    public void TakeDamage(int amount)
//    {
//        if (IsDead) return;
//        CurrentHP = Mathf.Max(0, CurrentHP - Mathf.Max(0, amount));
//        OnDamaged?.Invoke(amount, CurrentHP);
//        if (CurrentHP <= 0) Die();
//    }

//    public void Heal(int amount)
//    {
//        if (IsDead) return;
//        CurrentHP = Mathf.Min(MaxHP, CurrentHP + Mathf.Max(0, amount));
//    }
//    //public void Heal(int amount, bool allowOverheal = false)
//    //{
//    //    if (IsDead) return;
//    //    if (allowOverheal)
//    //    {
//    //        CurrentHP = CurrentHP + Mathf.Max(0, amount); // 上限無視
//    //    }
//    //    else
//    //    {
//    //        CurrentHP = Mathf.Min(MaxHP, CurrentHP + Mathf.Max(0, amount));
//    //    }


//    private void Die()
//    {
//        if (IsDead == false) return; // 二重保険
//        OnDead?.Invoke();
//    }
//}
