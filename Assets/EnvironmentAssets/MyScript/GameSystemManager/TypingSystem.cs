using System.Collections;
using UnityEngine;
using TMPro; //TMproを使用できるようにする

public class TypingSystem : MonoBehaviour
{
    [SerializeField] MainCameraFollow mainCameraFollow;
    [SerializeField] public TextMeshPro dialogueText; //TextComponent
    [SerializeField] GameObject speechBunddle;

    float typeSpeed = 0.02f; //textが表示されるSpeed??
    float commaBreakSpeed = 0.4f;
    float lineBreakSpeed = 0.5f;
    float destroyLimit = 3f;

    public static bool isTalking = false;

    Coroutine typingCoroutine; //Croutine型？

    public void StartDialogue(string sentence) //引数に出力したい文字を代入
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);
        dialogueText.text = string.Empty;

        typingCoroutine = StartCoroutine(WritingDialogue(sentence));
    }

    IEnumerator WritingDialogue(string sentence)
    {
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            if (letter == '\n')
            {
                yield return new WaitForSeconds(lineBreakSpeed);
            }
            else if (letter == '、')
            {
                yield return new WaitForSeconds(commaBreakSpeed);
            }
            else
            {
                yield return new WaitForSeconds(typeSpeed);
            }
        }

        yield return new WaitForSeconds(destroyLimit);
        dialogueText.text = string.Empty;
        speechBunddle.SetActive(false);
        isTalking = false;
        mainCameraFollow.isClamped = true;
    }
}
