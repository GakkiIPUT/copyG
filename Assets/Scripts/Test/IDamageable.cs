/// ダメージを受け取れる対象が実装するインターフェース 
public interface IDamageable
{
    void TakeDamage(int damage);

    /// 現在HPを返す
    int GetCurrentHealth();

    /// 最大HPを返す（必要なら）
    int GetMaxHealth();
}


//-----------モード無し
///// ダメージを受け取れる対象が実装するインターフェース
//public interface IDamageable
//{
//    void TakeDamage(int damage);
//}

