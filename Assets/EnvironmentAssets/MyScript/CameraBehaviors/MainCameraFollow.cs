using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCameraFollow : MonoBehaviour
{

    // mainCameraとの相対座標で決める？
    // mainCameraが上に行くとBackGroundが下に移る。Cameraが右に移るとBackGroundが左に移る。
    // 
    [SerializeField] Transform targetTransform; // プレイヤー
    [SerializeField] Camera fieldCamera;
    [SerializeField] Camera mainCamera;

    public Vector3 miniBound;
    public Vector3 maxBound;

    float halfHeight;
    float halfWidth;
    public bool isClamped = true;
    public bool isTutorial = true; //こっちは継続的なbool型
    void Start()
    {
        halfHeight = mainCamera.orthographicSize;
        halfWidth = halfHeight * mainCamera.aspect;
        Debug.Log($"halfHeight:{halfHeight}, halfWidth:{halfWidth}");

        // FieldCameraの視野範囲（Viewport: 左下と右上）をワールド座標に変換して保存
        miniBound = fieldCamera.ViewportToWorldPoint(new Vector3(0, 0, fieldCamera.nearClipPlane));
        maxBound = fieldCamera.ViewportToWorldPoint(new Vector3(1, 1, fieldCamera.nearClipPlane));
    }

    void LateUpdate()
    {
        // プレイヤーの位置に合わせてカメラの位置を更新
        Vector3 desiredPosition = new Vector3(targetTransform.position.x, targetTransform.position.y, transform.position.z);

        // 表示範囲をClamp
        if (isClamped)
        {
            float clampX = Mathf.Clamp(desiredPosition.x, miniBound.x + halfWidth, maxBound.x - halfWidth);
            if (!FieldCameraSwitch.isNonTutorialTrigger)
            {
                float clampY = Mathf.Clamp(desiredPosition.y, miniBound.y + halfHeight, maxBound.y - halfHeight -3f);
                transform.position = new Vector3(clampX, clampY, desiredPosition.z);
            }
            else if (FieldCameraSwitch.isNonTutorialTrigger)
            {
                Debug.Log ("起動している");
                float clampY = Mathf.Clamp(desiredPosition.y, miniBound.y + halfHeight, maxBound.y - halfHeight - 5.5f); //ここが起動しているか確認
                transform.position = new Vector3(clampX, clampY, desiredPosition.z);
            }
        }
        else if (!isClamped)
        {
            return;
        }
    }
}
