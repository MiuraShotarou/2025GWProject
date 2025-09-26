using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealSprintStock : MonoBehaviour, IRestorationSetActiveProvider
{
    // Start is called before the first frame update
    [SerializeField] ChangeColor playerChangeColor;
    [SerializeField] GameObject playerGameObject;
    [SerializeField] Animator whiteBerryAnimator;
    Color color;
    //this.gameObjectのTrigger内に入ったら、このオブジェクトのpositionをstatic変数に代入

    void OnTriggerEnter2D(Collider2D other)
    {
        GetComponent<Collider2D>().enabled = false; //必要
        playerGameObject.GetComponent<SpriteRenderer>().color = Color.white;
        whiteBerryAnimator.enabled = false;    //あたった瞬間にアニメーターを止める

        StartCoroutine(WaitForCustomSeconds(0.25f)); //Adjustment
        StartCoroutine(ChangeColorDissolution());
    }
    IEnumerator WaitForCustomSeconds(float i)
    {
        yield return new WaitForSeconds(i);
        foreach (var changeColor in FindObjectsOfType<ChangeColor>())
        {
            changeColor.sprintStock = 1;
        }
        BasePlayerMove.sprintStock = 1;
    }
    IEnumerator ChangeColorDissolution()
    {
        float blinkingTimer = 0f;
        float blinkingTimeLimit = 0.3f;
        float blinkingInterval = 0.1f;
        while (blinkingTimer < blinkingTimeLimit)
        {
            color = GetComponent<SpriteRenderer>().color;
            color.a = (color.a == 1f) ? 0f : 1f;
            GetComponent<SpriteRenderer>().color = color;
            yield return new WaitForSeconds(blinkingInterval);
            blinkingTimer += blinkingInterval;
        }
    }
    public void RestorationSetActive()
    {
        whiteBerryAnimator.enabled = true; //Errorの箇所
        GetComponent<Collider2D>().enabled = true;
        color = Color.white;
        GetComponent<SpriteRenderer>().color = color;
    }
}