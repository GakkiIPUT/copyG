using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class SpawnerUIManager : MonoBehaviour
{
    [SerializeField] private GameObject spawnerCanvas;
    [SerializeField] private PlacementController placer;

    [Header("表示設定")]
    [SerializeField, Tooltip("配置開始でパネルを閉じるか")] private bool closePanelOnPlacementStart = false;

    bool isOpen;

    void Update()
    {
        // ポーズ中は開閉操作禁止
        if (GamePauseManager.IsPaused) return;

#if ENABLE_INPUT_SYSTEM
        bool pressed = Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame;
#else
        bool pressed = Input.GetKeyDown(KeyCode.Tab);
#endif
        if (pressed)
        {
            isOpen = !isOpen;
            if (spawnerCanvas) spawnerCanvas.SetActive(isOpen);

            if (isOpen)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                Debug.Log("SpawnerCanvas を表示しました");
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                Debug.Log("SpawnerCanvas を非表示にしました");
            }
        }
    }

    // 公開: PlacementController への簡易アクセサ
    public PlacementController Placer => placer;

    // 公開: 現在プレビューで確定（ドラッグドロップ終了から呼ぶ）
    public void ConfirmPlacement()
    {
        if (placer != null && placer.IsPlacing)
        {
            placer.ConfirmPlacement();
        }
    }

    public void PlaceSpawnerPrefab(GameObject spawnerPrefab)
    {
        InternalStart(spawnerPrefab, -1);
    }

    public void PlaceSpawnerPrefabWithCost(GameObject spawnerPrefab, int cost)
    {
        InternalStart(spawnerPrefab, cost);
    }

    private void InternalStart(GameObject prefab, int overrideCost)
    {
        if (GamePauseManager.IsPaused)
        {
            Debug.Log("[SpawnerUI] ポーズ中のため配置開始不可");
            return;
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (placer && prefab)
        {
            if (overrideCost >= 0)
                placer.StartPlacementModeWithCost(prefab, overrideCost);
            else
                placer.StartPlacementMode(prefab);

            if (closePanelOnPlacementStart && spawnerCanvas)
            {
                spawnerCanvas.SetActive(false);
                isOpen = false;
            }
        }
        else
        {
            Debug.LogWarning("[SpawnerUIManager] placer または prefab 未設定");
        }
    }
}
