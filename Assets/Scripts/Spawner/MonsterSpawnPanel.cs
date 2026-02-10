using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MonsterSpawnPanel : MonoBehaviour
{
    [Header("Catalog & Managers")]
    [SerializeField] private MonsterSpawnCatalog catalog;
    [SerializeField] private SpawnerUIManager spawnerUIManager;
    [SerializeField] private DPManager dpManager;

    [Header("UI")]
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private Button buttonTemplate;

    [Header("表示設定")]
    [SerializeField] private bool autoBuildOnStart = true;

    private void Start()
    {
        if (autoBuildOnStart)
            BuildButtons();
    }

    public void BuildButtons()
    {
        if (catalog == null || buttonTemplate == null || buttonContainer == null)
        {
            Debug.LogWarning("[MonsterSpawnPanel] 必要な参照が不足しています");
            return;
        }

        // 既存ボタン掃除（テンプレート以外）
        for (int i = buttonContainer.childCount - 1; i >= 0; i--)
        {
            var child = buttonContainer.GetChild(i);
            if (child != buttonTemplate.transform)
                Destroy(child.gameObject);
        }

        foreach (var entry in catalog.entries)
        {
            if (entry == null || entry.spawnerPrefab == null) continue;

            Button btn = Instantiate(buttonTemplate, buttonContainer);
            btn.gameObject.SetActive(true);

            // 表示テキスト
            var txt = btn.GetComponentInChildren<TMP_Text>();
            if (txt != null)
            {
                string dn = string.IsNullOrEmpty(entry.displayName) ? entry.monsterName : entry.displayName;
                txt.text = $"{dn}\nDP:{entry.cost}";
            }

            // アイコン
            var img = btn.GetComponentInChildren<Image>();
            if (img != null && entry.icon != null)
            {
                img.sprite = entry.icon;
                img.enabled = true;
            }

            // リスナー登録
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                TryStartPlacement(entry);
            });

            // ドラッグ＆ドロップ用コンポーネントを付与
            var drag = btn.gameObject.AddComponent<DragSpawnButton>();
            drag.entry = entry;
            drag.spawnerUI = spawnerUIManager;
            drag.dpManager = dpManager;
        }
    }

    private void TryStartPlacement(MonsterSpawnEntry entry)
    {
        if (dpManager != null && dpManager.CurrentDP < entry.cost)
        {
            Debug.Log("[MonsterSpawnPanel] コスト不足");
            return;
        }

        if (spawnerUIManager == null)
        {
            Debug.LogWarning("[MonsterSpawnPanel] SpawnerUIManager 未設定");
            return;
        }

        // DPは配置確定時に消費したい場合 → PlacementController 側で overrideCost を参照し消費
        // 先に消費したい場合はここで dpManager.ConsumeDP(entry.cost) を呼ぶ構成にもできる
        spawnerUIManager.PlaceSpawnerPrefabWithCost(entry.spawnerPrefab, entry.cost);
    }
}