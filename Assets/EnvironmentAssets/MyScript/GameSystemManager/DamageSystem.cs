using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageSystem : MonoBehaviour
{
    // Start is called before the first frame update
    GameObject targetGameObject;

    // Update is called once per frame

    void OnCollisionEnter2D(Collision2D collision) 
    {
        targetGameObject = collision.gameObject;
        HealthSystem healthSystem = targetGameObject.GetComponent<HealthSystem>();
        Color targetColor = targetGameObject.GetComponent<SpriteRenderer>().color;
        if (targetColor != GetComponent<SpriteRenderer>().color)
        {
            StartCoroutine(healthSystem.DecreaseHealth(1));
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        targetGameObject = collision.gameObject;
        HealthSystem healthSystem = targetGameObject.GetComponent<HealthSystem>();
        Color targetColor = targetGameObject.GetComponent<SpriteRenderer>().color;
        if (targetColor != GetComponent<SpriteRenderer>().color)
        {
            StartCoroutine(healthSystem.DecreaseHealth(1));
        }
    }
}
