using UnityEngine;
using TMPro;

public class DPManager : MonoBehaviour
{
    public static DPManager Instance { get; private set; }

    [SerializeField] private int maxDP = 100;     // 最大DP
    [SerializeField] private int currentDP;       // 現在のDP
    [SerializeField] private TMP_Text dpText;     // DP表示用UI

    public int CurrentDP => currentDP;

    private void Awake()
    {
        // シングルトン化
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        currentDP = maxDP;
        UpdateDPText();
    }

    // DP消費
    public bool ConsumeDP(int amount)
    {
        if (currentDP >= amount)
        {
            currentDP -= amount;
            UpdateDPText();
            return true;
        }
        return false;
    }

    // DP加算
    //public void AddDP(int amount)
    //{
    //    currentDP = Mathf.Min(currentDP + amount, maxDP);
    //    UpdateDPText();
    //}
    public void AddDP(int amount)
    {
        Debug.Log($"[DPManager] 加算前: {currentDP}, 加算量: {amount}");

        //currentDP = Mathf.Min(currentDP + amount, maxDP);
        currentDP += amount;

        Debug.Log($"[DPManager] 加算後: {currentDP}");

        UpdateDPText();
    }

    // UI表示更新
    private void UpdateDPText()
    {
        if (dpText != null)
        {
            dpText.text = $"{currentDP}";
        }
    }
}



//シングルトン無し
//using UnityEngine;
//using TMPro;

//public class DPManager : MonoBehaviour
//{
//    [SerializeField] private int maxDP = 100;           // 最大DP
//    [SerializeField] private int currentDP;             // 現在のDP
//    [SerializeField] private TMP_Text dpText;           // TextMeshProでUI表示

//    public int CurrentDP => currentDP;

//    private void Awake()
//    {
//        currentDP = maxDP;
//        UpdateDPText();
//    }

//    /// DPを消費する
//    public bool ConsumeDP(int amount)
//    {
//        if (currentDP >= amount)
//        {
//            currentDP -= amount;
//            UpdateDPText();
//            return true;
//        }
//        else
//        {
//            Debug.Log("DPが足りません");
//            return false;
//        }
//    }

//    /// DPを回復する
//    public void AddDP(int amount)
//    {
//        currentDP = Mathf.Min(currentDP + amount, maxDP);
//        UpdateDPText();
//    }

//    private void UpdateDPText()
//    {
//        //Debug.Log(currentDP);

//        if (dpText != null)
//            dpText.text = $"DP: {currentDP}";
//    }
//}
