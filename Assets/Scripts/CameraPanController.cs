using UnityEngine;

public class CameraPanController : MonoBehaviour
{
    public float panSpeed = 0.01f;
    public float keyPanSpeed = 5f; // WASD用の速度(ユニット/秒)

    private Vector3 lastMousePosition;
    private bool isPanning = false;

    void Update()
    {
        // ミドルクリックでドラッグパン
        if (Input.GetMouseButtonDown(2))
        {
            isPanning = true;
            lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(2))
        {
            isPanning = false;
        }

        if (isPanning)
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;

            // XY 平面でパン（既存仕様を維持）
            Vector3 move = new Vector3(-delta.x * panSpeed, -delta.y * panSpeed, 0f);
            transform.Translate(move, Space.Self);

            lastMousePosition = Input.mousePosition;
        }

        // WASD でのパン（XY 平面、既存仕様に合わせる）
        Vector3 keyMove = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) keyMove += new Vector3(0f, 1f, 0f);
        if (Input.GetKey(KeyCode.S)) keyMove += new Vector3(0f, -1f, 0f);
        if (Input.GetKey(KeyCode.A)) keyMove += new Vector3(-1f, 0f, 0f);
        if (Input.GetKey(KeyCode.D)) keyMove += new Vector3(1f, 0f, 0f);

        if (keyMove.sqrMagnitude > 0f)
        {
            transform.Translate(keyMove.normalized * keyPanSpeed * Time.deltaTime, Space.Self);
        }
    }
}

//Z軸動かない
//public class CameraPanController : MonoBehaviour
//{
//    public float panSpeed = 0.1f; // パンの速度（調整可能）

//    private Vector3 lastMousePosition;
//    private bool isPanning = false;

//    void Update()
//    {
//        // マウスのミドルボタン（ホイールボタン）が押されたらパン開始
//        if (Input.GetMouseButtonDown(2)) // 2 = Middle Mouse Button
//        {
//            isPanning = true;
//            lastMousePosition = Input.mousePosition;
//        }

//        // マウスのミドルボタンが離されたらパン終了
//        if (Input.GetMouseButtonUp(2))
//        {
//            isPanning = false;
//        }

//        if (isPanning)
//        {
//            Vector3 delta = Input.mousePosition - lastMousePosition;
//            Vector3 move = new Vector3(-delta.x * panSpeed, 0f, -delta.z * panSpeed); // XZ軸の移動
//            transform.Translate(move, Space.Self); // カメラのローカル方向で移動
//            lastMousePosition = Input.mousePosition;
//        }
//    }
//}
