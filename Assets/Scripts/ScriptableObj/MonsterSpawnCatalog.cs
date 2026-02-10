using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Monster Spawn Catalog")]
public class MonsterSpawnCatalog : ScriptableObject
{
    public List<MonsterSpawnEntry> entries = new List<MonsterSpawnEntry>();
}

[Serializable]
public class MonsterSpawnEntry
{
    public string monsterName;          // 表示/ログ用。Prefab内部で使うなら一致させる
    public GameObject spawnerPrefab;    // 実際に配置するプレハブ（TestMonsterSpawner 等）
    public Sprite icon;                 // ボタン用アイコン（任意）
    public string displayName;          // ボタン表示名
    [TextArea] public string description; // 任意説明
    public int cost = 10;               // この種類の配置コスト（DP）
}