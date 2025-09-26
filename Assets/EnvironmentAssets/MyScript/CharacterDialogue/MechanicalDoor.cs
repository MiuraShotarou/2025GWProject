using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MechanicalDoor : MonoBehaviour
{
    [SerializeField] MainCameraFollow mainCameraFollow;
    [SerializeField] TypingSystem typingSystem;
    [SerializeField] Camera mainCamera;
    [SerializeField] Collider2D collider2D;
    [SerializeField] GameObject speechBunddle;
    [SerializeField] RectTransform rightJaw;
    [SerializeField] RectTransform leftJaw;

    float dialogueCount = 0;
    float moveJawDuration = 0.2f;
    string currentDialogue;
    bool isSilence = false;
    // isTrigger‚É‚ ‚½‚Á‚Ä‚¢‚Ä‚©‚ÂSpaceKey‚ð‰Ÿ‚µ‚½‚Æ‚«
    private void Start()
    {
        speechBunddle.SetActive(false);
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")
            && Input.GetButtonDown("AirHold")
            && !TypingSystem.isTalking)
        {
            TypingSystem.isTalking = true;
            mainCameraFollow.isClamped = false;

            Debug.Log(dialogueCount);

            switch (dialogueCount)
            {
                case 0:
                    currentDialogue = DialogueMemory.MechanicalDoor1;
                    break;
                case 1:
                    currentDialogue = DialogueMemory.MechanicalDoor2;
                    break;
                case 2:
                    currentDialogue = DialogueMemory.MechanicalDoor3;
                    break;
                case 3:
                    isSilence = true;
                    break;
                case 4:
                    currentDialogue = DialogueMemory.MechanicalDoor4;
                    break;
                case 5:
                    currentDialogue = DialogueMemory.MechanicalDoor5;
                    break;
                case 6:
                    currentDialogue = DialogueMemory.MechanicalDoor6;
                    break;
                case 7:
                    isSilence = true;
                    break;
            }

            dialogueCount += 1;
            Vector3 position = mainCamera.transform.position;
            position.y = 2f;
            mainCamera.transform.position = position;
            StartCoroutine(MoveJaw());

            if (!isSilence)
            {
                speechBunddle.SetActive(true);
                typingSystem.StartDialogue(currentDialogue);
            }
            else
            {
                speechBunddle.SetActive(false);
                typingSystem.StartDialogue(" ");
                typingSystem.dialogueText.text = string.Empty;
            }

            isSilence = false;

            if (dialogueCount > 7)
            {
                dialogueCount = 0;
            }
        }
    }

    IEnumerator MoveJaw()
    {
        for (int i = 0; i < 8; i++)
        {
            if (i % 2 == 0)
            {
                yield return new WaitForSeconds(moveJawDuration);
                Vector3 right = rightJaw.position;
                Vector3 left = leftJaw.position;
                right.z = -1f;
                left.z = -1f;
                rightJaw.position = right;
                leftJaw.position = left;
            }
            else if (i % 2 != 0)
            {
                yield return new WaitForSeconds(moveJawDuration);
                Vector3 right = rightJaw.position;
                Vector3 left = leftJaw.position;
                right.z = 2f;
                left.z = 2f;
                rightJaw.position = right;
                leftJaw.position = left;
            }
        }
    }
}
