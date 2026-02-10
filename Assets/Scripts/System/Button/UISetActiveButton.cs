using UnityEngine;
using UnityEngine.UI;


// UI用の汎用ボタンスクリプト
// ・押すと指定したUIをON
// ・押すと指定したUIをOFF
// 図鑑・メニュー・設定画面などで使い回せる
public class UISetActiveButton : MonoBehaviour
{
    [Header("ON にする UI（複数可）")]
    [SerializeField]
    private GameObject[] enableTargets;

    [Header("OFF にする UI（複数可）")]
    [SerializeField]
    private GameObject[] disableTargets;

    // Button コンポーネント
    private Button button;

    private void Awake()
    {
        // Button を取得
        button = GetComponent<Button>();

        // ボタンが押されたら OnClick を呼ぶ
        button.onClick.AddListener(OnClick);
    }


    // ボタンが押された時の処理
    private void OnClick()
    {
        // 指定された UI を ON にする
        foreach (var ui in enableTargets)
        {
            if (ui != null)
                ui.SetActive(true);
        }

        // 指定された UI を OFF にする
        foreach (var ui in disableTargets)
        {
            if (ui != null)
                ui.SetActive(false);
        }
    }
}

