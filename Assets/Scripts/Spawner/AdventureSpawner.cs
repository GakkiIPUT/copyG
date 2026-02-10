using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AdventureSpawner : MonoBehaviour
{
    [Header("アドベンチャーデータベース")]
    [SerializeField] private AdventurerDatabase adventurerDatabase;

    [Header("ステージデータベース")]
    [SerializeField] private StageDatabase stageDatabase;

    [Header("使用するステージ名")]
    [SerializeField] private string selectedStageName = "Stage1";

    [Header("スポーンポイント設定")]
    public List<Transform> spawnPoints = new List<Transform>();

    [Header("自動開始")]
    [SerializeField] private bool playOnStart = true;

    private StageData currentStage;
    private List<GameObject> activeAdventurers = new List<GameObject>();
    private bool spawning = false;

    public bool IsSpawning => spawning;
    public bool AllWavesFinished { get; private set; } = false;

    private void Start()
    {
        if (stageDatabase == null)
        {
            Debug.LogError("StageDatabase が設定されていません！");
            return;
        }

        currentStage = stageDatabase.GetStageByName(selectedStageName);
        if (currentStage == null)
        {
            Debug.LogError($"指定されたステージ '{selectedStageName}' が見つかりません！");
            return;
        }

        // 子オブジェクトをスポーンポイントとして自動登録
        if (spawnPoints.Count == 0)
        {
            foreach (Transform child in transform)
            {
                spawnPoints.Add(child);
            }
        }

        if (playOnStart)
        {
            StartSpawning();
        }
    }

    /// スポーン開始
    public void StartSpawning()
    {
        if (!spawning)
        {
            AllWavesFinished = false;
            StartCoroutine(SpawnRoutine());
        }
    }

    /// スポーン停止
    public void StopSpawning()
    {
        StopAllCoroutines();
        spawning = false;
    }

    /// 全ウェーブ管理
    private IEnumerator SpawnRoutine()
    {
        if (adventurerDatabase == null || stageDatabase == null)
        {
            Debug.LogError("[AdventureSpawner] Database 未設定");
            yield break;
        }

        currentStage = stageDatabase.GetStageByName(selectedStageName);
        if (currentStage == null)
        {
            Debug.LogError($"[AdventureSpawner] ステージ '{selectedStageName}' が見つかりません");
            yield break;
        }

        if (spawnPoints.Count == 0)
        {
            Debug.LogError("[AdventureSpawner] spawnPoints が空です");
            yield break;
        }

        Debug.Log($"=== ステージ '{currentStage.stageName}' 開始 ===");

        for (int i = 0; i < currentStage.waves.Count; i++)
        {
            WaveData wave = currentStage.waves[i];
            Debug.Log($"Wave {i + 1} 開始（{wave.waveDuration}秒）");

            spawning = true;

            // 各スポーン設定を並列で実行
            foreach (var info in wave.spawnInfos)
            {
                StartCoroutine(SpawnAdventurerGroup(info, wave.waveDuration));
            }

            yield return new WaitForSeconds(wave.waveDuration);
            spawning = false;

            Debug.Log($"Wave {i + 1} 終了");
        }

        Debug.Log($"=== ステージ '{currentStage.stageName}' 全ウェーブ終了 ===");
        AllWavesFinished = true;
    }

    /// 指定された設定でアドベンチャーをスポーン
    private IEnumerator SpawnAdventurerGroup(AdventurerSpawnInfo info, float waveDuration)
    {
        AdventurerData data = adventurerDatabase.GetDataByName(info.adventurerName);
        if (data == null || data.adventurerPrefab == null)
        {
            Debug.LogWarning($"[AdventureSpawner] Adventurer '{info.adventurerName}' が不正です");
            yield break;
        }

        // Prefab がシーン参照でないか確認
        if (data.adventurerPrefab.scene.IsValid())
        {
            Debug.LogError($"[AdventureSpawner] Prefab は Project 上のアセットを指定してください");
            yield break;
        }

        int spawnedCount = 0;
        float timer = 0f;

        while (timer < waveDuration && spawnedCount < info.spawnCount)
        {
            // 破棄済みオブジェクトを整理
            activeAdventurers.RemoveAll(a => a == null);

            Transform spawnPoint = GetRandomSpawnPoint();
            if (spawnPoint != null)
            {
                GameObject adventurer =
                    Instantiate(data.adventurerPrefab, spawnPoint.position, Quaternion.identity);

                activeAdventurers.Add(adventurer);
                spawnedCount++;
            }

            yield return new WaitForSeconds(info.spawnInterval);
            timer += info.spawnInterval;
        }
    }

    /// ランダムなスポーンポイント取得
    private Transform GetRandomSpawnPoint()
    {
        if (spawnPoints.Count == 0) return null;
        return spawnPoints[Random.Range(0, spawnPoints.Count)];
    }
}



//maxSimultaneousあり------------------------------------------
//using UnityEngine;
//using System.Collections;
//using System.Collections.Generic;

//public class AdventureSpawner : MonoBehaviour
//{
//    [Header("アドベンチャーデータベース")]
//    [SerializeField] private AdventurerDatabase adventurerDatabase;

//    [Header("ステージデータベース")]
//    [SerializeField] private StageDatabase stageDatabase;

//    [Header("使用するステージ名")]
//    [SerializeField] private string selectedStageName = "Stage1";

//    [Header("スポーンポイント設定")]
//    public List<Transform> spawnPoints = new List<Transform>();

//    [Header("自動開始")]
//    [SerializeField] private bool playOnStart = true; // TODO: from GameLoopManager integration

//    private StageData currentStage;
//    private List<GameObject> activeAdventurers = new List<GameObject>();
//    private bool spawning = false;

//    public bool IsSpawning => spawning;                                 // 進行中フラグ（参照用）
//    public bool AllWavesFinished { get; private set; } = false;         // 全ウェーブ終了（参照用）

//    private void Start()
//    {
//        if (stageDatabase == null)
//        {
//            Debug.LogError("StageDatabase が設定されていません！");
//            return;
//        }

//        currentStage = stageDatabase.GetStageByName(selectedStageName);

//        if (currentStage == null)
//        {
//            Debug.LogError($"指定されたステージ '{selectedStageName}' が StageDatabase に見つかりません！");
//            return;
//        }

//        // 子オブジェクトを自動でスポーンポイントとして登録
//        if (spawnPoints.Count == 0)
//        {
//            foreach (Transform child in transform)
//            {
//                spawnPoints.Add(child);
//            }
//        }

//        if (playOnStart)
//        {
//            StartSpawning(); // TODO: from GameLoopManager integration
//        }
//    }

//    // 外部（GameLoopManager）から開始指示
//    public void StartSpawning()
//    {
//        if (!spawning)
//        {
//            AllWavesFinished = false; // リセット
//            StartCoroutine(SpawnRoutine());
//        }
//    }

//    // 外部（GameLoopManager）から停止指示（任意利用）
//    public void StopSpawning()
//    {
//        StopAllCoroutines();
//        spawning = false;
//    }

//    private IEnumerator SpawnRoutine()
//    {
//        // 安全化チェック
//        if (adventurerDatabase == null)
//        {
//            Debug.LogError("[AdventureSpawner] adventurerDatabase が未設定です");
//            yield break;
//        }
//        if (stageDatabase == null)
//        {
//            Debug.LogError("[AdventureSpawner] stageDatabase が未設定です");
//            yield break;
//        }
//        currentStage = stageDatabase.GetStageByName(selectedStageName);
//        if (currentStage == null)
//        {
//            Debug.LogError($"[AdventureSpawner] ステージ '{selectedStageName}' が見つかりません");
//            yield break;
//        }
//        if (spawnPoints == null || spawnPoints.Count == 0)
//        {
//            Debug.LogError("[AdventureSpawner] spawnPoints が空です。スポーン位置を設定してください");
//            yield break;
//        }

//        Debug.Log($"=== ステージ '{currentStage.stageName}' スポーン開始 ===");

//        for (int i = 0; i < currentStage.waves.Count; i++)
//        {
//            WaveData currentWave = currentStage.waves[i];
//            Debug.Log($"Wave {i + 1} 開始（{currentWave.waveDuration} 秒）");

//            spawning = true;

//            foreach (var info in currentWave.spawnInfos)
//            {
//                StartCoroutine(SpawnAdventurerGroup(info, currentWave.waveDuration));
//            }

//            yield return new WaitForSeconds(currentWave.waveDuration);
//            spawning = false;

//            Debug.Log($"Wave {i + 1} 終了");
//        }

//        Debug.Log($"=== ステージ '{currentStage.stageName}' 全ウェーブ終了 ===");
//        AllWavesFinished = true;
//    }

//    private IEnumerator SpawnAdventurerGroup(AdventurerSpawnInfo info, float waveDuration)
//    {
//        AdventurerData data = adventurerDatabase.GetDataByName(info.adventurerName);
//        if (data == null)
//        {
//            Debug.LogWarning($"[AdventureSpawner] Adventurer '{info.adventurerName}' がデータベースに見つかりません。");
//            yield break;
//        }

//        if (data.adventurerPrefab == null)
//        {
//            Debug.LogError($"[AdventureSpawner] '{info.adventurerName}' の Prefab が未設定です（AdventurerDatabase を確認）。");
//            yield break;
//        }

//        // シーン上のオブジェクトを参照していないかチェック（Prefabアセットを割り当てること）
//        if (data.adventurerPrefab.scene.IsValid())
//        {
//            Debug.LogError($"[AdventureSpawner] '{info.adventurerName}' の参照がシーンインスタンスです。Project の Prefab アセットを AdventurerDatabase に割り当ててください。参照: {data.adventurerPrefab.name}");
//            yield break;
//        }

//        int spawnedCount = 0;
//        float timer = 0f;

//        while (timer < waveDuration && spawnedCount < info.spawnCount)
//        {
//            // 破棄済みを整理
//            activeAdventurers.RemoveAll(a => a == null);

//            if (activeAdventurers.Count < info.maxSimultaneous)
//            {
//                Transform spawnPoint = GetRandomSpawnPoint();
//                if (spawnPoint != null)
//                {
//                    var prefab = data.adventurerPrefab;
//                    if (prefab == null)
//                    {
//                        Debug.LogWarning($"[AdventureSpawner] 実行中に Prefab 参照が失われました: {info.adventurerName}");
//                        yield break;
//                    }

//                    GameObject adventurer = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
//                    if (adventurer != null)
//                    {
//                        activeAdventurers.Add(adventurer);
//                        spawnedCount++;
//                    }
//                }
//                else
//                {
//                    Debug.LogWarning("[AdventureSpawner] SpawnPoint が未設定です");
//                }
//            }

//            yield return new WaitForSeconds(info.spawnInterval);
//            timer += info.spawnInterval;
//        }
//    }

//    private Transform GetRandomSpawnPoint()
//    {
//        if (spawnPoints.Count == 0) return null;
//        int index = Random.Range(0, spawnPoints.Count);
//        return spawnPoints[index];
//    }
//}


//-----------------------------ステージリスト前
//using UnityEngine;
//using System.Collections;
//using System.Collections.Generic;

//public class AdventureSpawner : MonoBehaviour
//{
//    [Header("アドベンチャーデータベース")]
//    [SerializeField] private AdventurerDatabase adventurerDatabase;

//    [Header("ステージデータ")]
//    [SerializeField] private StageData stageData;

//    [Header("スポーンポイント設定")]
//    public List<Transform> spawnPoints = new List<Transform>();

//    private List<GameObject> activeAdventurers = new List<GameObject>();
//    private bool spawning = false;

//    private void Start()
//    {
//        if (stageData == null)
//        {
//            Debug.LogError("StageData が設定されていません！");
//            return;
//        }

//        // 子オブジェクトを自動でスポーンポイントとして登録
//        if (spawnPoints.Count == 0)
//        {
//            foreach (Transform child in transform)
//            {
//                spawnPoints.Add(child);
//            }
//        }

//        StartCoroutine(SpawnRoutine());
//    }

//    private IEnumerator SpawnRoutine()
//    {
//        Debug.Log($"=== ステージ '{stageData.stageName}' スポーン開始 ===");

//        for (int i = 0; i < stageData.waves.Count; i++)
//        {
//            WaveData currentWave = stageData.waves[i];
//            Debug.Log($"Wave {i + 1} 開始（{currentWave.waveDuration} 秒）");

//            spawning = true;

//            foreach (var info in currentWave.spawnInfos)
//            {
//                StartCoroutine(SpawnAdventurerGroup(info, currentWave.waveDuration));
//            }

//            yield return new WaitForSeconds(currentWave.waveDuration);
//            spawning = false;

//            Debug.Log($"Wave {i + 1} 終了");
//        }

//        Debug.Log($"=== ステージ '{stageData.stageName}' 全ウェーブ終了 ===");
//    }

//    private IEnumerator SpawnAdventurerGroup(AdventurerSpawnInfo info, float waveDuration)
//    {
//        AdventurerData data = adventurerDatabase.GetDataByName(info.adventurerName);
//        if (data == null)
//        {
//            Debug.LogWarning($"Adventurer '{info.adventurerName}' がデータベースに見つかりません。");
//            yield break;
//        }

//        int spawnedCount = 0;
//        float timer = 0f;

//        while (timer < waveDuration && spawnedCount < info.spawnCount)
//        {
//            activeAdventurers.RemoveAll(a => a == null);

//            if (activeAdventurers.Count < info.maxSimultaneous)
//            {
//                Transform spawnPoint = GetRandomSpawnPoint();
//                if (spawnPoint != null)
//                {
//                    GameObject adventurer = Instantiate(data.adventurerPrefab, spawnPoint.position, Quaternion.identity);
//                    activeAdventurers.Add(adventurer);
//                    spawnedCount++;
//                }
//            }

//            yield return new WaitForSeconds(info.spawnInterval);
//            timer += info.spawnInterval;
//        }
//    }

//    private Transform GetRandomSpawnPoint()
//    {
//        if (spawnPoints.Count == 0) return null;
//        int index = Random.Range(0, spawnPoints.Count);
//        return spawnPoints[index];
//    }
//}



//------------でも
//using UnityEngine;
//using System.Collections;
//using System.Collections.Generic;

//[System.Serializable]
//public class AdventurerSpawnInfo
//{
//    [Header("アドベンチャー設定")]
//    public string adventurerName;   // AdventurerDatabase から名前で参照
//    public int spawnCount = 1;      // このウェーブで出す数
//    public float spawnInterval = 1f;// 出現間隔
//    public int maxSimultaneous = 3; // 同時に存在できる数
//}

//[System.Serializable]
//public class WaveData
//{
//    [Header("ウェーブ設定")]
//    public float waveDuration = 30f; // ウェーブ全体の時間
//    public List<AdventurerSpawnInfo> spawnInfos = new List<AdventurerSpawnInfo>();
//}

//public class AdventureSpawner : MonoBehaviour
//{
//    [Header("アドベンチャーデータベース")]
//    [SerializeField] private AdventurerDatabase adventurerDatabase;

//    [Header("ウェーブ構成")]
//    public List<WaveData> waves = new List<WaveData>();

//    [Header("スポーンポイント設定")]
//    public List<Transform> spawnPoints = new List<Transform>();

//    private List<GameObject> activeAdventurers = new List<GameObject>();
//    private bool spawning = false;

//    private void Start()
//    {
//        // 子オブジェクトを自動でスポーンポイントとして登録
//        if (spawnPoints.Count == 0)
//        {
//            foreach (Transform child in transform)
//            {
//                spawnPoints.Add(child);
//            }
//        }

//        StartCoroutine(SpawnRoutine());
//    }

//    private IEnumerator SpawnRoutine()
//    {
//        Debug.Log("=== スポーン開始 ===");

//        for (int i = 0; i < waves.Count; i++)
//        {
//            WaveData currentWave = waves[i];
//            Debug.Log($"Wave {i + 1} 開始（{currentWave.waveDuration} 秒）");

//            spawning = true;

//            // 各アドベンチャータイプをウェーブ内で生成
//            foreach (var info in currentWave.spawnInfos)
//            {
//                StartCoroutine(SpawnAdventurerGroup(info, currentWave.waveDuration));
//            }

//            yield return new WaitForSeconds(currentWave.waveDuration);
//            spawning = false;
//            Debug.Log($"Wave {i + 1} 終了");

//            // 次のウェーブまでのインターバルを置きたい場合
//            // yield return new WaitForSeconds(5f);
//        }

//        Debug.Log("=== 全ウェーブ終了 ===");
//    }

//    private IEnumerator SpawnAdventurerGroup(AdventurerSpawnInfo info, float waveDuration)
//    {
//        AdventurerData data = adventurerDatabase.GetDataByName(info.adventurerName);
//        if (data == null)
//        {
//            Debug.LogWarning($"Adventurer '{info.adventurerName}' がデータベースに見つかりません。");
//            yield break;
//        }

//        int spawnedCount = 0;
//        float timer = 0f;

//        while (timer < waveDuration && spawnedCount < info.spawnCount)
//        {
//            // 同時数の制限を確認
//            activeAdventurers.RemoveAll(a => a == null); // 死亡などで破壊されたものを除去
//            if (activeAdventurers.Count < info.maxSimultaneous)
//            {
//                Transform spawnPoint = GetRandomSpawnPoint();
//                if (spawnPoint != null)
//                {
//                    GameObject adventurer = Instantiate(data.adventurerPrefab, spawnPoint.position, Quaternion.identity);
//                    activeAdventurers.Add(adventurer);
//                    spawnedCount++;
//                }
//            }

//            yield return new WaitForSeconds(info.spawnInterval);
//            timer += info.spawnInterval;
//        }
//    }

//    private Transform GetRandomSpawnPoint()
//    {
//        if (spawnPoints.Count == 0) return null;
//        int index = Random.Range(0, spawnPoints.Count);
//        return spawnPoints[index];
//    }
//}

