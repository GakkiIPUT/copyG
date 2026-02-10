using UnityEngine;

using UnityEngine.SceneManagement;

#if ENABLE_INPUT_SYSTEM

using UnityEngine.InputSystem;

#endif

public class GamePauseManager : MonoBehaviour

{

    public static GamePauseManager Instance { get; private set; }

    public static bool IsPaused { get; private set; }

    [Header("参照")]

    [SerializeField] private GameObject pauseMenuCanvas;   // ポーズメニューのルートCanvas（非表示開始推奨）

    [Header("設定")]

    [SerializeField] private string titleSceneName = "Title";

    [SerializeField] private bool useTimeScalePause = true;

    public System.Action<bool> OnPauseChanged;

    private void Awake()

    {

        if (Instance != null && Instance != this)

        {

            Destroy(gameObject);

            return;

        }

        Instance = this;

        if (pauseMenuCanvas) pauseMenuCanvas.SetActive(false);

    }

    private void Update()

    {

#if ENABLE_INPUT_SYSTEM

        bool esc = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

#else

        bool esc = Input.GetKeyDown(KeyCode.Escape);

#endif

        if (esc)

        {

            TogglePause();

        }

    }

    public void TogglePause()

    {

        SetPaused(!IsPaused);

    }

    public void SetPaused(bool paused)

    {

        if (IsPaused == paused) return;

        IsPaused = paused;

        // UI表示

        if (pauseMenuCanvas) pauseMenuCanvas.SetActive(IsPaused);

        // TimeScale

        if (useTimeScalePause)

            Time.timeScale = IsPaused ? 0f : 1f;

        // カーソル制御

        if (IsPaused)

        {

            Cursor.visible = true;

            Cursor.lockState = CursorLockMode.None;

            // 進行中の設置プレビューを強制キャンセル

            var placers = FindObjectsOfType<PlacementController>();

            foreach (var p in placers) p.ForceCancelPlacement();

        }

        //else    ポーズ→シーン移動でマウス操作出来なくなる

        //{

        //    // 必要ならロック復帰（ゲーム仕様に合わせて変更）

        //    Cursor.visible = false;

        //    Cursor.lockState = CursorLockMode.Locked;

        //}

        // NavMeshAgent を一時停止（再開時は MonsterController 側で再設定）

        var monsters = FindObjectsOfType<MonsterController>();

        foreach (var m in monsters)

        {

            if (m.agent != null && m.agent.enabled)

                m.agent.isStopped = IsPaused;

        }

        OnPauseChanged?.Invoke(IsPaused);

        Debug.Log(IsPaused ? "[Pause] ポーズ開始" : "[Pause] ポーズ解除");

    }

    public void ReturnToTitle()

    {

        // タイトルへ戻るボタンから呼ばれる

        if (useTimeScalePause) Time.timeScale = 1f; // 念のため解除

        IsPaused = false;

        Debug.Log("[Pause] タイトルへ戻ります: " + titleSceneName);

        SceneManager.LoadScene(titleSceneName);

    }

}
