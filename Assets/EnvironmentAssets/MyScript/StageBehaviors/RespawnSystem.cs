using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnSystem : MonoBehaviour
{
    public static Vector3 respawnPosition;
    //this.gameObjectのTrigger内に入ったら、このオブジェクトのpositionをstatic変数に代入
    void OnTriggerEnter2D(Collider2D other)
    {
        respawnPosition = GetComponent<Transform>().position;
    }
}
