using UnityEngine;

public class GameOverTrigger : MonoBehaviour
{
    // オブジェクトが破壊されたときに呼ばれるUnityイベント
    private void OnDestroy()
    {
        // シーン終了時（ゲーム終了時）には呼ばれないようにチェック
        if (Application.isPlaying)
        {
            GameOverManager.ShowGameOver();
        }
    }
}
