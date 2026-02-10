using UnityEngine;
using UnityEngine.EventSystems;

public class DragSpawnButton : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    public MonsterSpawnEntry entry;
    public SpawnerUIManager spawnerUI;
    public DPManager dpManager;

    // ドラッグ開始で配置モード開始
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (entry == null || spawnerUI == null) return;

        // DPチェックは開始時に行う（不足なら開始しない）
        if (dpManager != null && dpManager.CurrentDP < entry.cost)
        {
            Debug.Log("[DragSpawnButton] DP不足のため配置開始不可");
            return;
        }

        spawnerUI.PlaceSpawnerPrefabWithCost(entry.spawnerPrefab, entry.cost);
    }

    // ドラッグ終了で確定配置
    public void OnEndDrag(PointerEventData eventData)
    {
        if (spawnerUI == null) return;

        // 配置モード中なら現在プレビュー位置で確定
        spawnerUI.ConfirmPlacement();
    }
}