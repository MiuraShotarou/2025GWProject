using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChackPointSyatem : MonoBehaviour
{
    [SerializeField] Animator animator;
    void OnTriggerEnter2D(Collider2D other)
    {
        GetComponent<Collider2D>().enabled = false;

        foreach (var changeColor in FindObjectsOfType<ChangeColor>())
        {
            changeColor.sprintStock = 1;
            changeColor.airHoldStock = 1;
            StartCoroutine(changeColor.WaitForWhiteColorChangeCoroutine(0f));
        }

        BasePlayerMove.sprintStock = 1;
        BasePlayerMove.airHoldStock = 1;

        StartCoroutine(FlagActiveCoroutine());
    }
    IEnumerator FlagActiveCoroutine()
    {
        Debug.Log("FlagActiveCoroutine‚ÍŒÄ‚Î‚ê‚Ä‚¢‚é");
        GetComponent<Transform>().localPosition = new Vector3(0.25f, -0.5f, 0);
        GetComponent<Transform>().localRotation = Quaternion.Euler(0f, 0f, -66.75f);
        Debug.Log("Pos: " + GetComponent<Transform>().localPosition + " Rot: " + GetComponent<Transform>().localRotation);
        yield return new WaitForSeconds(0.2f);
        GetComponent<Transform>().localPosition = new Vector3(0.2f, -0.3f, 0);
        GetComponent<Transform>().localRotation = Quaternion.Euler(0f, 0f, -43.5f);
        yield return new WaitForSeconds(0.2f);
        GetComponent<Transform>().localPosition = new Vector3(0.12f, -0.12f, 0);
        GetComponent<Transform>().localRotation = Quaternion.Euler(0f, 0f, -20.25f);
        yield return new WaitForSeconds(0.1f);
        GetComponent<Transform>().localPosition = new Vector3(0f, 0f, 0);
        GetComponent<Transform>().localRotation = Quaternion.Euler(0f, 0f, 3f);
        animator.Play("FlagIdle");
    }
}
