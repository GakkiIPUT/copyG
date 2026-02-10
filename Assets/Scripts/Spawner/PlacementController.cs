using UnityEngine;
using UnityEngine.AI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlacementController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask placementMask;
    [SerializeField] private float yOffset = 0.02f;
    [SerializeField] private bool alignToSurface = true;

    [Header("DP")]
    [SerializeField] private DPManager dpManager;
    [SerializeField] private int dpCostPerPlacement = 10;

    [Header("Placement Mode")]
    [SerializeField] private bool use2DPhysics = false;
    [SerializeField] private int placementLayer2D = 0;

    [Header("Preview設定")]
    [SerializeField, Tooltip("プレビューから戦闘/AIロジックを除去する")] private bool sanitizePreviewLogic = true;
    [SerializeField, Tooltip("プレビュー色の透明度")] private float previewAlpha = 0.6f;
    [SerializeField, Tooltip("プレビュー用にタグを外す")] private bool untagPreview = true;

    private GameObject prefabToPlace;
    private GameObject previewInstance;
    private bool isPlacing;
    private int overrideCost = -1;

    void Start()
    {
        if (!mainCamera) mainCamera = Camera.main;
    }

    public void StartPlacementMode(GameObject spawnerPrefab)
    {
        StartPlacementInternal(spawnerPrefab, -1);
    }

    public void StartPlacementModeWithCost(GameObject spawnerPrefab, int cost)
    {
        StartPlacementInternal(spawnerPrefab, cost);
    }

    private void StartPlacementInternal(GameObject spawnerPrefab, int cost)
    {
        if (GamePauseManager.IsPaused)
        {
            Debug.Log("[Placement] ポーズ中のため開始不可");
            return;
        }

        if (!spawnerPrefab)
        {
            Debug.LogWarning("[Placement] StartPlacementMode: Prefab なし");
            return;
        }

        int required = cost >= 0 ? cost : dpCostPerPlacement;
        if (dpManager != null && dpManager.CurrentDP < required)
        {
            Debug.Log("[Placement] DP不足で開始不可");
            return;
        }

        CleanupPreview();

        prefabToPlace = spawnerPrefab;
        overrideCost = cost;

        // 実プレハブを複製
        previewInstance = Instantiate(spawnerPrefab);
        previewInstance.name = $"PREVIEW_{spawnerPrefab.name}";

        // Previewロジック除去
        SanitizePreview(previewInstance);

        isPlacing = true;
        Debug.Log(cost >= 0
            ? $"[Placement] 配置モード開始(コスト {cost}): {spawnerPrefab.name}"
            : $"[Placement] 配置モード開始(標準コスト {dpCostPerPlacement}): {spawnerPrefab.name}");
    }

    void Update()
    {
        if (GamePauseManager.IsPaused)
        {
            return;
        }

        if (!isPlacing || previewInstance == null) return;

#if ENABLE_INPUT_SYSTEM
        bool confirm = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool cancel  = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        Vector2 mousePos = Mouse.current != null ? Mouse.current.position.ReadValue() : (Vector2)Input.mousePosition;
#else
        bool confirm = Input.GetMouseButtonDown(0);
        bool cancel  = Input.GetKeyDown(KeyCode.Escape);
        Vector2 mousePos = Input.mousePosition;
#endif

        bool positioned = false;

        if (!use2DPhysics)
        {
            Ray ray = mainCamera.ScreenPointToRay(mousePos);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, placementMask))
            {
                Vector3 pos = hit.point + Vector3.up * yOffset;
                Quaternion rot = alignToSurface ? Quaternion.FromToRotation(Vector3.up, hit.normal) : Quaternion.identity;
                previewInstance.transform.SetPositionAndRotation(pos, rot);
                positioned = true;
            }
        }
        else
        {
            Vector3 world = mainCamera.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, Mathf.Abs(mainCamera.transform.position.z)));
            Vector2 p2 = new Vector2(world.x, world.y);
            int mask2D = 1 << placementLayer2D;
            RaycastHit2D hit2D = Physics2D.Raycast(p2, Vector2.zero, 0f, mask2D);
            if (hit2D.collider != null)
            {
                Vector3 pos = new Vector3(hit2D.point.x, hit2D.point.y, 0f);
                previewInstance.transform.position = pos;
                previewInstance.transform.rotation = Quaternion.identity;
                positioned = true;
            }
        }

        if (!positioned)
        {
            Plane plane = new Plane(Vector3.up, Vector3.zero);
            Ray ray = mainCamera.ScreenPointToRay(mousePos);
            if (plane.Raycast(ray, out float enter))
            {
                Vector3 pos = ray.GetPoint(enter) + Vector3.up * yOffset;
                previewInstance.transform.SetPositionAndRotation(pos, Quaternion.identity);
            }
        }

        if (confirm) TryPlaceAtPreview();
        if (cancel)  CancelPlacement();
    }

    // 公開: 配置中かどうか
    public bool IsPlacing => isPlacing;

    // 公開: 現在のプレビュー位置で確定配置（UIのドロップから呼ぶ）
    public void ConfirmPlacement()
    {
        TryPlaceAtPreview();
    }

    private void TryPlaceAtPreview()
    {
        if (GamePauseManager.IsPaused) return;
        if (prefabToPlace == null || previewInstance == null) return;

        int cost = overrideCost >= 0 ? overrideCost : dpCostPerPlacement;
        if (dpManager != null && !dpManager.ConsumeDP(cost))
        {
            Debug.Log("[Placement] DP不足のため確定失敗");
            return;
        }

        // 実オブジェクト配置（プレビューで無効化したコンポーネントは影響しない）
        var go = Instantiate(prefabToPlace, previewInstance.transform.position, previewInstance.transform.rotation);
        Debug.Log($"[Placement] {go.name} を配置 (消費DP:{cost})");

        FinishPlacement();
    }

    private void FinishPlacement()
    {
        isPlacing = false;
        prefabToPlace = null;
        overrideCost = -1;
        CleanupPreview();
        Debug.Log("[Placement] 配置モード終了");
    }

    private void CancelPlacement()
    {
        isPlacing = false;
        prefabToPlace = null;
        overrideCost = -1;
        CleanupPreview();
        Debug.Log("[Placement] 配置キャンセル");
    }

    public void ForceCancelPlacement()
    {
        if (!isPlacing && previewInstance == null) return;
        CancelPlacement();
    }

    private void CleanupPreview()
    {
        if (previewInstance != null) Destroy(previewInstance);
        previewInstance = null;
    }

    private void SanitizePreview(GameObject obj)
    {
        // Collider 無効化（既存）
        foreach (var col in obj.GetComponentsInChildren<Collider>())
            col.enabled = false;

        // NavMeshAgent 無効化
        foreach (var agent in obj.GetComponentsInChildren<NavMeshAgent>())
            agent.enabled = false;

        if (sanitizePreviewLogic)
        {
            // モンスター制御系スクリプト無効化
            foreach (var mc in obj.GetComponentsInChildren<MonsterController>())
                mc.enabled = false;
            foreach (var mh in obj.GetComponentsInChildren<MonsterHealth>())
                mh.enabled = false;
            foreach (var aura in obj.GetComponentsInChildren<MonsterAliveAura>())
                aura.enabled = false;
            foreach (var death in obj.GetComponentsInChildren<MonsterDeathEffect>())
                death.enabled = false;
        }

        if (untagPreview)
            obj.tag = "Untagged";

        // 見た目半透明
        SetPreviewAlpha(obj, previewAlpha);
    }

    private void SetPreviewAlpha(GameObject root, float alpha)
    {
        foreach (var r in root.GetComponentsInChildren<Renderer>())
        {
            foreach (var mat in r.materials)
            {
                if (mat.HasProperty("_Color"))
                {
                    var c = mat.color; c.a = alpha; mat.color = c;
                    // 透過レンダリング強制（必要なら）
                    if (mat.HasProperty("_Surface"))
                    {
                        // URP Lit などで透明化する場合の簡易設定（任意）
                        mat.SetFloat("_Surface", 1f);
                    }
                }
            }
        }
    }
}
