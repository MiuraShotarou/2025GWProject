using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TellSpaceKey : MonoBehaviour
{
    [SerializeField] Collider2D collider2D;
    [SerializeField] GameObject tellSpaceKey;

    float firstTime;
    float timer;

    private void Start()
    {
        tellSpaceKey.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            firstTime = Time.time;
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            timer = Time.time - firstTime;

            if (timer >= 4f)
            {
                tellSpaceKey.SetActive(true);
            }

            if (Input.GetButtonDown("AirHold"))
            {
                Destroy(this.gameObject);
            }
        }
    }
}
