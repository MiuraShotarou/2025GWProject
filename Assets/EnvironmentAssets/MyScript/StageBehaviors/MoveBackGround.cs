using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveBackGround : MonoBehaviour
{
    [SerializeField] Camera mainCamera;

    Vector2 mainPosition;// Y -1.9 X -4.498529
    Vector2 movePosition;

    float moveMultiplier = 0.9f;

    private void Start()
    {
        GetComponent<Transform>().position = new Vector2(0, 0);
    }

    // Cameraのポジションが動いたときだけ、ここのtransformも動く
    // 遷移時は動かす処理を停止させ、動いた後に復帰する。？？

    // Update is called once per frame
    void LateUpdate()
    {
        // mainCameraPositionを取得し続ける。
        // mainCameraPosiiton × (実数の倍率(0.1)) = BackGroundPosition
        mainPosition = mainCamera.GetComponent<Transform>().position;
        movePosition = mainPosition * moveMultiplier;
        GetComponent<Transform>().position = movePosition;

        // Larpを使うとしたら？？
        // updateなので、start end は使えない。
        // 
    }
}
