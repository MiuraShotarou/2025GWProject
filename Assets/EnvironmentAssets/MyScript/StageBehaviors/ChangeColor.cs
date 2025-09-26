using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    float moveX;
    float moveY;
    bool isAirHold;
    public int sprintStock = 1;
    public int airHoldStock = 1; //ここから　　インターフェースで起動
    //BacckgroundImage
    //PlayerImage
    //AudioSorce clip
    Color targetColor;
    Color currentColor;
    Color switchColor;

    //カラーチェンジ するたびに　SprintStockが回復する。
    //時間があれば、すべての色ごとに一回ずつしか変化できない仕様にしてもよい
    private void Update()
    {
        moveX = Input.GetAxisRaw("Horizontal"); //(1, 0, -1)
        moveY = Input.GetAxisRaw("Vertical");　//(1, 0, -1)

        if (Input.GetButtonDown("Sprint")
            && !isAirHold
            && (moveX != 0 || moveY !=0)
            && sprintStock > 0)
        {
            sprintStock -= 1;
            Debug.Log("Colorのほうが減少");

            switch ((moveX, moveY))
            {
                case (0, 1):
                    switchColor = new Color32(255, 0, 0, 255); //赤
                    break;
                case (1, 1):
                    switchColor = new Color32(255, 255, 0, 255); //黄
                    break;
                case (-1, 1):
                    switchColor = new Color32(255, 125, 0, 255); //オレンジ
                    break;
                case (1, 0):
                    switchColor = new Color32(50, 230, 0, 255); //緑
                    break;
                case (1, -1):
                    switchColor = new Color32(0, 255, 255, 255); //ターコイズブルー
                    break;
                case (-1, 0):
                    switchColor = new Color32(255, 130, 255, 255); //ピンク
                    break;
                case (-1, -1):
                    switchColor = new Color32(50, 0, 125, 255); //紫
                    break;
                case (0, -1):
                    switchColor = new Color32(0, 0, 255, 255); //青
                    break;
            }

            GetComponent<SpriteRenderer>().color = switchColor;
        }

        if (Input.GetButtonDown("AirHold")
            && airHoldStock > 0
            && CompareTag("Player"))
        {
            isAirHold = true;
            switchColor = new Color32(70, 70, 70, 255);
            GetComponent<SpriteRenderer>().color = switchColor;
        }

        if (Input.GetButtonUp("AirHold")
            && airHoldStock > 0)
        {
            sprintStock = 1;
            airHoldStock -= 1;
            StartCoroutine(WaitForWhiteColorChangeCoroutine(0.4f));
        }
    }

    public IEnumerator WaitForWhiteColorChangeCoroutine(float i)
    {
        yield return new WaitForSeconds(i);
        switchColor = new Color32(255, 255, 255, 255);
        GetComponent<SpriteRenderer>().color = switchColor;
        isAirHold = false;
    }
}
