using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveColorGround : MonoBehaviour
{
    [SerializeField] GameObject playerGameobject;
    [SerializeField] GameObject targetGameObject;

    Color playerColor;

    Rigidbody2D rigidbody2D;

    // Update is called once per frame
    void Update()
    {
        playerColor = playerGameobject.GetComponent<SpriteRenderer>().color;

        if (playerColor == GetComponent<SpriteRenderer>().color)
        {
            targetGameObject.SetActive(true);
        }
        else if (playerColor != GetComponent<SpriteRenderer>().color)
        {
            targetGameObject.SetActive(false);
        }

    }
}
