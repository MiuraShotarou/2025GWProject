using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NonActiveColorGround : MonoBehaviour
{
    [SerializeField] GameObject playerGameobject;

    [SerializeField] GameObject targetGround;
    Color playerColor;

    Rigidbody2D rigidbody2D;

    // Update is called once per frame
    void Update()
    {
        playerColor = playerGameobject.GetComponent<SpriteRenderer>().color;

        if (playerColor != GetComponent<SpriteRenderer>().color)
        {
            targetGround.GetComponent<Collider2D>().isTrigger = false;
        }
        else
        {
            targetGround.GetComponent<Collider2D>().isTrigger = true;
        }
    }
}