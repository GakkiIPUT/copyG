using UnityEngine;

public class GameTimer : MonoBehaviour
{
    // ▼ Inspector で設定可能なゲーム時間（秒）
    [SerializeField] private float startTime = 120f;

    // ▼ UIに現在の時間を表示するためのテキスト
    [SerializeField] private TMPro.TextMeshProUGUI timerText;

    // ▼ 時間が 0 になったら表示するクリアパネル
    [SerializeField] private GameObject clearPanel;

    // ▼ 内部用：現在の残り時間
    private float currentTime;

    // ▼ ゲームがすでに終了しているかどうか判定
    private bool isGameOver = false;


    private void Start()
    {
        // ゲーム開始時に残り時間を初期化
        currentTime = startTime;

        // クリアパネルは最初は非表示
        if (clearPanel != null)
            clearPanel.SetActive(false);

        UpdateTimerUI();
    }


    private void Update()
    {
        // すでに終了していたら Update の処理を止める
        if (isGameOver) return;

        // 残り時間を減らす
        currentTime -= Time.deltaTime;

        // マイナスにならないように clamp
        if (currentTime <= 0)
        {
            currentTime = 0;
            TimeUp();   // 時間切れ処理へ
        }

        // UI 更新
        UpdateTimerUI();
    }


    // ▼ 時間切れになったときに呼ばれる処理
    private void TimeUp()
    {
        isGameOver = true;

        // ゲーム時間を止める
        Time.timeScale = 0f;

        // クリアパネルを表示
        if (clearPanel != null)
            clearPanel.SetActive(true);
    }


    // ▼ UI の時間表示を mm:ss に変換
    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);

        // 例： "01:23"
        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}

