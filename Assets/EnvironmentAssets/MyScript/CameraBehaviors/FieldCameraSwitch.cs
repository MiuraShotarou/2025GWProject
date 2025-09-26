using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class FieldCameraSwitch : MonoBehaviour
{
    [SerializeField] MainCameraFollow mainCameraFollow;
    [SerializeField] Camera fieldCamera;
    [SerializeField] Camera mainCamera;
    [SerializeField] GameObject player;
    float moveXfield = 50f;
    float moveYfield = 20f;
    float moveXmain = 36.5f;
    float moveYmain = 16f; //
    float moveDuration = 0.5f;
    float adjustmentPosition = 7f;

    bool isMoving = false;
    public static bool isNonTutorialTrigger = false; //Trigger的なbool型
    Rigidbody2D rigidbody2D; //ベクトルをリセット
    void Update()
    {
        if (isMoving) return;

        if (GetComponent<Transform>().position == new Vector3(150, 0, -10))
        {
            isNonTutorialTrigger = true;
        }

        Vector2 playerPos = player.transform.position;
        Vector3 bottomLeft = fieldCamera.ViewportToWorldPoint(new Vector3(0, 0, fieldCamera.nearClipPlane));
        Vector3 topRight = fieldCamera.ViewportToWorldPoint(new Vector3(1, 1, fieldCamera.nearClipPlane));
        rigidbody2D = player.GetComponent<Rigidbody2D>();

        Debug.Log($"CameraPosition{mainCamera.transform.position}");

        if (playerPos.x > topRight.x)
        {
            mainCameraFollow.isClamped = false;
            playerPos.x = playerPos.x + adjustmentPosition;
            rigidbody2D.velocity = Vector2.zero;
            player.transform.position = playerPos;
            rigidbody2D.simulated = false;
            StartCoroutine(MoveCamera((Vector3.right * moveXfield), (Vector3.right * moveXmain)));
        }
        else if (playerPos.x < bottomLeft.x)
        {
            mainCameraFollow.isClamped = false;
            playerPos.x = playerPos.x - adjustmentPosition;
            rigidbody2D.velocity = Vector2.zero; //ベクトルをリセット
            player.transform.position = playerPos;
            rigidbody2D.simulated = false;
            StartCoroutine(MoveCamera((Vector3.left * moveXfield), (Vector3.left * moveXmain)));
        }
        else if (playerPos.y > topRight.y)
        {
            mainCameraFollow.isClamped = false;
            playerPos.x = playerPos.y + adjustmentPosition;
            rigidbody2D.velocity = Vector2.zero; //ベクトルをリセット
            player.transform.position = playerPos;
            rigidbody2D.simulated = false;
            StartCoroutine(MoveCamera((Vector3.up * moveYfield), (Vector3.up * moveYmain)));
        }
        else if (playerPos.y < (bottomLeft.y - 3f))
        {
            mainCameraFollow.isClamped = false;
            playerPos.x = playerPos.y - adjustmentPosition;
            rigidbody2D.velocity = Vector2.zero; //ベクトルをリセット
            player.transform.position = playerPos;
            rigidbody2D.simulated = false;
            StartCoroutine(MoveCamera((Vector3.down * moveYfield), (Vector3.down * moveYmain)));
        }
    }

    IEnumerator MoveCamera(Vector3 deltaFiled, Vector3 deltaMain)
    {
        isMoving = true;
        Vector3 startField = transform.position;
        Vector3 endField = startField + deltaFiled;
        Vector3 startMain = mainCamera.transform.position;
        Vector3 endMain = startMain + deltaMain;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);
            transform.position = Vector3.Lerp(startField, endField, t);
            mainCamera.transform.position = Vector3.Lerp(startMain, endMain, t);
            yield return null;
        }

        mainCameraFollow.miniBound = fieldCamera.ViewportToWorldPoint(new Vector3(0, 0, fieldCamera.nearClipPlane));
        mainCameraFollow.maxBound = fieldCamera.ViewportToWorldPoint(new Vector3(1, 1, fieldCamera.nearClipPlane));
        transform.position = endField;
        rigidbody2D.simulated = true;
        yield return new WaitForSeconds(0.5f);
        isMoving = false;
        mainCameraFollow.isClamped = true;
    }
}
