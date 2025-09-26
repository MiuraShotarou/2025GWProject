using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorFlagSystem : MonoBehaviour, IRestorationSetActiveProvider, IRestorationColorProvider
{
    [SerializeField] GameObject playerGameObject;
    [SerializeField] Collider2D collider2D;

    float blinkingInterval = 0.2f;
    float blinkingTimeLimit = 0.6f;
    Color playerColor;
    Color flagColor;
    Vector3 playerColor3;
    Vector3 flagColor3;


    //isTrigger = true Ç≈ê⁄êGîªíËÇ…Ç»ÇÈÅB
    //isTrigger = false Ç≈è’ìÀîªíËÇ…Ç»ÇÈÅB
    private void Start()
    {
        flagColor = GetComponent<SpriteRenderer>().color;
        flagColor3 = new Vector3(flagColor.r, flagColor.g, flagColor.b);
    }

    private void Update()
    {
        playerColor = playerGameObject.GetComponent<SpriteRenderer>().color;
        playerColor3 = new Vector3(playerColor.r, playerColor.g, playerColor.b);

        if (playerColor3 == flagColor3)
        {
            collider2D.isTrigger = true;
        }
        else if (playerColor3 != flagColor3)
        {
            collider2D.isTrigger = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        StartCoroutine(BlinkingColorCoroutine());
        //if (ìÒâÒñ⁄ÇÃSprintÇ»ÇÁ
        //blinkingInterval = (íZÇ¢éûä‘)
        //StartCoroutine(BlinkingColorCoroutine());
        //)

        //äÓñ{ÇÕa == 30f
        //å„îºÇÕa == 10f
    }

    IEnumerator BlinkingColorCoroutine()
    {
        float blinkingTimer = 0f;
        while (blinkingTimer < blinkingTimeLimit)
        {
            flagColor.a = (flagColor.a == 0.0333333f) ? 0f : 0.0333333f;
            GetComponent<SpriteRenderer>().color = flagColor;
            yield return new WaitForSeconds(blinkingInterval);
            blinkingTimer += blinkingInterval;
        }

        gameObject.SetActive(false);
    }

    public void RestorationSetActive()
    {
        gameObject.SetActive(true);
    }
    public void RestorationColor()
    {
        flagColor.a = 1f;
        GetComponent<SpriteRenderer>().color = flagColor;
    }
}
