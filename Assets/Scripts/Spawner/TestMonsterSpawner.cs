using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestMonsterSpawner : MonoBehaviour
{
    [Header("データ参照")]
    [SerializeField] private MonsterDatabase monsterDatabase; // モンスターのデータベース

    [Header("スポーン設定")]
    [SerializeField] private string monsterName;  // スポーンさせたいモンスター名
    [SerializeField] private Transform spawnPoint; // スポーン位置
    [SerializeField] private int spawnCount = 1;   // 1回にスポーンさせる数
    [SerializeField] private bool autoSpawnOnStart = true; // Start時に自動スポーンするか

    private List<GameObject> spawnedMonsters = new List<GameObject>(); // 管理リスト
    private Coroutine spawnCoroutine;

    private void Start()
    {
        if (autoSpawnOnStart)
        {
            StartSpawning();
        }
    }

    /// スポーン開始
    public void StartSpawning()
    {
        if (spawnCoroutine == null)
            spawnCoroutine = StartCoroutine(SpawnLoop());
    }

    /// スポーン停止
    public void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    /// 永続的にモンスターをスポーンするコルーチン
    private IEnumerator SpawnLoop()
    {
        MonsterData data = monsterDatabase.GetDataByName(monsterName);

        if (data == null)
        {
            Debug.LogError($"MonsterDatabase に {monsterName} が見つかりませんでした");
            yield break;
        }

        while (true) // 無限ループ
        {
            for (int i = 0; i < spawnCount; i++)
            {
                if (data.monsterPrefab != null)
                {
                    Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
                    GameObject monster = Instantiate(data.monsterPrefab, pos, Quaternion.identity);
                    spawnedMonsters.Add(monster);
                }
                else
                {
                    Debug.LogWarning($"{monsterName} の Prefab が設定されていません");
                }
            }

            yield return new WaitForSeconds(data.spawnTime); // spawnTimeごとに繰り返し
        }
    }

    /// スポーン済みモンスターを全削除する
    public void ClearSpawnedMonsters()
    {
        foreach (var monster in spawnedMonsters)
        {
            if (monster != null)
                Destroy(monster);
        }
        spawnedMonsters.Clear();
    }
}
