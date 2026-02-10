using UnityEngine;

using UnityEngine.SceneManagement;

using UnityEngine.UI;

// ボタンを押すと指定したシーンへ遷移する

// ・ポーズ中の場合は自動でポーズ解除してから遷移する

public class SceneButton : MonoBehaviour

{

    [Header("遷移先シーン名")]

    [SerializeField] private string nextSceneName;

    private void Awake()

    {

        // Button が付いている前提

        var button = GetComponent<Button>();

        if (button != null)

        {

            button.onClick.AddListener(OnButtonClicked);

        }

        else

        {

            Debug.LogError("Buttonコンポーネントが見つかりません。Button付きオブジェクトに付けてください。");

        }

    }

    private void OnButtonClicked()

    {

        // シーン名未設定チェック

        if (string.IsNullOrEmpty(nextSceneName))

        {

            Debug.LogError("遷移先のシーン名が設定されていません。Inspectorで設定してください。");

            return;

        }

        // ===== ポーズ中なら解除 =====

        if (GamePauseManager.IsPaused)

        {

            // Instance が存在する場合のみ解除

            if (GamePauseManager.Instance != null)

            {

                GamePauseManager.Instance.SetPaused(false);

            }

            else

            {

                // 念のため TimeScale を戻す（安全策）

                Time.timeScale = 1f;

            }

        }

        // ===== シーン遷移 =====

        SceneManager.LoadScene(nextSceneName);

    }

}
