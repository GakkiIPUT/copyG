using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "StageDatabase", menuName = "Scriptable Objects/StageDatabase")]
public class StageDatabase : ScriptableObject
{
    [Header("ステージ一覧")]
    public List<StageData> stages = new List<StageData>();

    /// ステージ名で検索してStageDataを取得
    public StageData GetStageByName(string stageName)
    {
        return stages.Find(s => s.stageName == stageName);
    }
}

[System.Serializable]
public class StageData
{
    [Header("ステージ名")]
    public string stageName;

    [Header("ウェーブ情報")]
    public List<WaveData> waves = new List<WaveData>();
}

[System.Serializable]
public class WaveData
{
    [Header("ウェーブ設定")]
    public float waveDuration = 30f; // ウェーブ全体の時間
    public List<AdventurerSpawnInfo> spawnInfos = new List<AdventurerSpawnInfo>();
}

[System.Serializable]
public class AdventurerSpawnInfo
{
    [Header("アドベンチャー設定")]
    public string adventurerName;    // AdventurerDatabase から名前で参照
    public int spawnCount = 1;       // このウェーブで出す総数
    public float spawnInterval = 1f; // 出現間隔
}



//maxSimultaneousあり------------------------------------------
//using UnityEngine;
//using System.Collections.Generic;

//[CreateAssetMenu(fileName = "StageDatabase", menuName = "Scriptable Objects/StageDatabase")]
//public class StageDatabase : ScriptableObject
//{
//    [Header("ステージ一覧")]
//    public List<StageData> stages = new List<StageData>();

//    /// ステージ名で検索してStageDataを取得
//    public StageData GetStageByName(string stageName)
//    {
//        return stages.Find(s => s.stageName == stageName);
//    }
//}

//[System.Serializable]
//public class StageData
//{
//    [Header("ステージ名")]
//    public string stageName;

//    [Header("ウェーブ情報")]
//    public List<WaveData> waves = new List<WaveData>();
//}

//[System.Serializable]
//public class WaveData
//{
//    [Header("ウェーブ設定")]
//    public float waveDuration = 30f; // ウェーブ全体の時間
//    public List<AdventurerSpawnInfo> spawnInfos = new List<AdventurerSpawnInfo>();
//}

//[System.Serializable]
//public class AdventurerSpawnInfo
//{
//    [Header("アドベンチャー設定")]
//    public string adventurerName;    // AdventurerDatabase から名前で参照
//    public int spawnCount = 1;       // このウェーブで出す数
//    public float spawnInterval = 1f; // 出現間隔
//    public int maxSimultaneous = 3;  // 同時に存在できる数
//}


//--------------------------------------ステージリスト前
//using UnityEngine;
//using System.Collections.Generic;

//[CreateAssetMenu(fileName = "StageData", menuName = "Scriptable Objects/StageData")]
//public class StageData : ScriptableObject
//{
//    [Header("ステージ名")]
//    public string stageName;

//    [Header("ウェーブ情報")]
//    public List<WaveData> waves = new List<WaveData>();
//}

//[System.Serializable]
//public class WaveData
//{
//    [Header("ウェーブ設定")]
//    public float waveDuration = 30f; // ウェーブ全体の時間
//    public List<AdventurerSpawnInfo> spawnInfos = new List<AdventurerSpawnInfo>();
//}

//[System.Serializable]
//public class AdventurerSpawnInfo
//{
//    [Header("アドベンチャー設定")]
//    public string adventurerName;    // AdventurerDatabase から名前で参照
//    public int spawnCount = 1;       // このウェーブで出す数
//    public float spawnInterval = 1f; // 出現間隔
//    public int maxSimultaneous = 3;  // 同時に存在できる数
//}
