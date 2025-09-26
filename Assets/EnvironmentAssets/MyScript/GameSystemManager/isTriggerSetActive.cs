using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class isTriggerSetActive : MonoBehaviour
{
    [SerializeField] GameObject targetObject;

    bool isActived = false;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetObject.SetActive(true);
            isActived = true;
        }
    }
}