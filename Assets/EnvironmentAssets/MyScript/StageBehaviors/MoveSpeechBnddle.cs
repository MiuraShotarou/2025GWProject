using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveSpeechBnddle : MonoBehaviour
{
    [SerializeField] RectTransform speechBunddle;
    [SerializeField] RectTransform speechText;

    float waitTime = 5f;
    void Start()
    {
        StartCoroutine(MoveSpeechBunddle());
    }
    IEnumerator MoveSpeechBunddle()
    {
        while (true)
        {
            speechBunddle.localPosition  = new Vector3(-0.21f, 0.18f, 0f);
            speechText.localPosition  = new Vector3(-0.21f, 0.18f, 0f);
            yield return new WaitForSeconds(waitTime);
            speechBunddle.localPosition  = new Vector3(0.18f, -0.12f, 0f);
            speechText.localPosition  = new Vector3(0.18f, -0.12f, 0f);
            yield return new WaitForSeconds(waitTime);
            speechBunddle.localPosition  = new Vector3(-0.15f, -0.21f, 0f);
            speechText.localPosition  = new Vector3(-0.15f, -0.21f, 0f);
            yield return new WaitForSeconds(waitTime);
            speechBunddle.localPosition  = new Vector3(0.12f, 0.06f, 0f);
            speechText.localPosition  = new Vector3(0.12f, 0.06f, 0f);
            yield return new WaitForSeconds(waitTime);
        }
    }
}
