using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// 指定した UI Image を一定時間ごとに表示・非表示させるスクリプト
// かつ、Image を常に最前面に表示する

public class UIImageToggleTimer : MonoBehaviour
{
    [Header("操作対象の Image")]
    [SerializeField]
    private Image targetImage;

    [Header("表示・非表示の時間設定")]
    [SerializeField]
    private float showDuration = 1.0f;

    [SerializeField]
    private float hideDuration = 1.0f;

    [Header("描画順制御")]
    [SerializeField]
    private int topSortingOrder = -1000; // 他UIより大きければOK

    private Canvas targetCanvas;

    private void Awake()
    {
        if (targetImage == null)
        {
            Debug.LogWarning("UIImageToggleTimer : targetImage が設定されていません");
            return;
        }

        // Image が属している Canvas を取得
        targetCanvas = targetImage.GetComponentInParent<Canvas>();

        if (targetCanvas != null)
        {
            // この Canvas だけソート順を上書き
            targetCanvas.overrideSorting = true;
            targetCanvas.sortingOrder = topSortingOrder;
        }
        else
        {
            Debug.LogWarning("UIImageToggleTimer : Canvas が見つかりません");
        }
    }

    private void OnEnable()
    {
        if (targetImage == null) return;

        StartCoroutine(ToggleRoutine());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }


    // Image の表示・非表示を繰り返すコルーチン
    private IEnumerator ToggleRoutine()
    {
        while (true)
        {
            // 非表示
            targetImage.enabled = false;
            yield return new WaitForSeconds(hideDuration);

            // 表示（最前面）
            targetImage.enabled = true;
            yield return new WaitForSeconds(showDuration);
        }
    }
}




////配置モード見えない--------------------------------------
//using UnityEngine;
//using UnityEngine.UI;
//using System.Collections;

//// 指定した UI Image を一定時間ごとに表示・非表示させるスクリプト
//// 暗転演出・点滅・フェード前処理などに使用可能
//public class UIImageToggleTimer : MonoBehaviour
//{
//    [Header("操作対象の Image")]

//    // ON / OFF を切り替える対象の Image
//    [SerializeField]
//    private Image targetImage;

//    [Header("表示・非表示の時間設定")]

//    // Image を表示している時間（秒）
//    [SerializeField]
//    private float showDuration = 1.0f;

//    // Image を非表示にしている時間（秒）
//    [SerializeField]
//    private float hideDuration = 1.0f;

//    private void OnEnable()
//    {
//        // Image が設定されていない場合は処理しない
//        if (targetImage == null)
//        {
//            Debug.LogWarning("UIImageToggleTimer : targetImage が設定されていません");
//            return;
//        }

//        StartCoroutine(ToggleRoutine());
//    }

//    private void OnDisable()
//    {
//        StopAllCoroutines();
//    }

//    // Image の表示・非表示を繰り返すコルーチン
//    private IEnumerator ToggleRoutine()
//    {
//        while (true)
//        {
//            // Image を非表示
//            targetImage.enabled = false;

//            // 非表示時間だけ待機
//            yield return new WaitForSeconds(hideDuration);

//            // Image を表示
//            targetImage.enabled = true;

//            // 表示時間だけ待機
//            yield return new WaitForSeconds(showDuration);
//        }
//    }
//}

