using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLoopManager : MonoBehaviour
{
    public enum GameState
    {
        Battle,
        ResultWin,
        ResultLose
    }

    [Header("設定")]
    [SerializeField] private AdventureSpawner adventureSpawner;
    [SerializeField] private string coreTag = "Core";
    [SerializeField] private string adventureTag = "Adventurer"; // タグ名

    [Header("勝利条件")]
    [Tooltip("ON: 『全ウェーブ終了』を待たずに『生存冒険者0』で即クリア")]
    [SerializeField] private bool winWhenAllAdventurersDefeated = true;

    [Header("UI(共通)")]
    [SerializeField] private GameObject winUI;
    [SerializeField] private GameObject loseUI;
    [SerializeField] private GameObject clearPanel;

    [Header("操作(デバッグ)")]
    [SerializeField] private KeyCode retryKey = KeyCode.R;
    [SerializeField] private KeyCode backToTitleKey = KeyCode.T;

    [SerializeField] private bool verboseAdventurerCountLog = false;

    private GameState currentState = GameState.Battle;
    private Coroutine battleWatchRoutine;
    private IDamageable coreHealth;

    // 追加：冒険者が一度でも出現したか（湧く前の0人即クリア防止）
    private bool everSawAdventurer = false;

    private void Awake()
    {
        Debug.Log("[GameLoop] Awake: activeSelf=" + gameObject.activeSelf + ", enabled=" + enabled);
    }

    private void OnEnable()
    {
        Debug.Log("[GameLoop] OnEnable: component enabled");
    }

    private void Start()
    {
        Debug.Log("[GameLoop] Start: begin init");
        if (clearPanel != null) clearPanel.SetActive(false);

        // 戦闘開始時は未観測扱い
        everSawAdventurer = false;

        Time.timeScale = 1f;
        SwitchState(GameState.Battle);
    }

    private void OnDisable()
    {
        Debug.Log("[GameLoop] OnDisable: component disabled");
    }

    private void OnDestroy()
    {
        Debug.Log("[GameLoop] OnDestroy: component destroyed");
    }

    private void Update()
    {
        if (currentState == GameState.ResultWin || currentState == GameState.ResultLose)
        {
            if (Input.GetKeyDown(retryKey))
            {
                ResumeTime();
                ReloadScene();
            }
            else if (Input.GetKeyDown(backToTitleKey))
            {
                ResumeTime();
                LoadTitleScene();
            }
        }
    }

    private void SwitchState(GameState next)
    {
        Debug.Log($"[GameLoop] SwitchState: {currentState} -> {next}");

        if (currentState == GameState.Battle)
        {
            if (battleWatchRoutine != null)
            {
                StopCoroutine(battleWatchRoutine);
                battleWatchRoutine = null;
            }
        }

        currentState = next;

        SetActiveSafe(winUI, currentState == GameState.ResultWin);
        SetActiveSafe(loseUI, currentState == GameState.ResultLose);

        if (currentState == GameState.ResultWin)
        {
            if (clearPanel != null) clearPanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else if (currentState == GameState.ResultLose)
        {
            if (clearPanel != null) clearPanel.SetActive(false);
        }
        else
        {
            if (clearPanel != null) clearPanel.SetActive(false);
            ResumeTime();
        }

        if (currentState == GameState.Battle)
        {
            if (adventureSpawner != null)
            {
                adventureSpawner.StartSpawning();
            }
            battleWatchRoutine = StartCoroutine(BattleLoop());
        }
    }

    private IEnumerator BattleLoop()
    {
        coreHealth = FindCoreHealth();

        while (true)
        {
            if (IsCoreDead())
            {
                SwitchState(GameState.ResultLose);
                yield break;
            }

            int alive = CountAliveAdventurers();
            if (alive > 0) everSawAdventurer = true;

            bool allAdventurersDefeated = alive == 0;

            if (winWhenAllAdventurersDefeated)
            {
                // 重要：冒険者を一度でも観測してから「全滅」を勝利条件にする
                if (everSawAdventurer && allAdventurersDefeated)
                {
                    SwitchState(GameState.ResultWin);
                    yield break;
                }
            }
            else
            {
                bool wavesFinished = (adventureSpawner != null && adventureSpawner.AllWavesFinished);
                if (wavesFinished && allAdventurersDefeated)
                {
                    SwitchState(GameState.ResultWin);
                    yield break;
                }
            }

            yield return null;
        }
    }

    private IDamageable FindCoreHealth()
    {
        GameObject core = GameObject.FindGameObjectWithTag(coreTag);
        if (core == null) return null;
        return core.GetComponent<IDamageable>();
    }

    private bool IsCoreDead()
    {
        if (coreHealth == null)
        {
            coreHealth = FindCoreHealth();
            if (coreHealth == null)
            {
                Debug.LogWarning("[GameLoop] CoreHealth を取得できないため敗北扱い");
                return true;
            }
        }
        return coreHealth.GetCurrentHealth() <= 0;
    }

    private int CountAliveAdventurers()
    {
        GameObject[] gos = null;
        try
        {
            gos = GameObject.FindGameObjectsWithTag(adventureTag);
        }
        catch (UnityException)
        {
            var allHealth = Object.FindObjectsOfType<AdventurerHealth>(includeInactive: true);
            int countFallback = 0;
            for (int i = 0; i < allHealth.Length; i++)
            {
                var hp = allHealth[i];
                if (hp == null) continue;
                if (!hp.IsDead) countFallback++;
            }
            return countFallback;
        }

        if (gos == null || gos.Length == 0) return 0;

        int count = 0;
        for (int i = 0; i < gos.Length; i++)
        {
            var go = gos[i];
            var hp = go.GetComponent<AdventurerHealth>();
            if (hp == null)
            {
                count++;
                continue;
            }

            if (!hp.IsDead) count++;
        }

        Debug.Log($"[GameLoop] 冒険者 生存数 計={count}");
        return count;
    }

    private void ReloadScene()
    {
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
    }

    private void LoadTitleScene()
    {
        SceneManager.LoadScene("Title");
    }

    private static void SetActiveSafe(GameObject obj, bool active)
    {
        if (obj != null) obj.SetActive(active);
    }

    private static void ResumeTime()
    {
        if (Time.timeScale != 1f) Time.timeScale = 1f;
    }
}