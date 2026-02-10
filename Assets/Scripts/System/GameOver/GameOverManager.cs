using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverUI;

    private static GameOverManager instance;

    private void Awake()
    {
        // シングルトン化（どこからでも呼べるように）
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public static void ShowGameOver()
    {
        if (instance != null && instance.gameOverUI != null)
        {
            instance.gameOverUI.SetActive(true);
            Debug.Log("ゲームオーバー表示！");
        }
        else
        {
            Debug.LogError("GameOverManager または UI が設定されていません。");
        }
    }
}

