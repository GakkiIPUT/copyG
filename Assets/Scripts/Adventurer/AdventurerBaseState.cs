using UnityEngine;

// ステートの基底クラス（全ステート共通）
public abstract class AdventurerBaseState
{
    // ステートの挙動を定義する抽象メソッド
    public abstract void Execute(AdventurerController adventurer);
}