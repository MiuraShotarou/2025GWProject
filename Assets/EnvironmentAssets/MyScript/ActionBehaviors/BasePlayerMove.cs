using System.Collections.Generic;
using System.Collections; //コルーチン用
using UnityEngine;

class BasePlayerMove : MonoBehaviour, IRestorationPositionProvider
{
    [SerializeField] HealthSystem healthSystem;
    [SerializeField] Rigidbody2D rigidbody2D;
    [SerializeField] Animator animator;

    int jumpStock = 1; //地面を離れてからジャンプできる回数
    public static int sprintStock = 1;
    public static int airHoldStock = 1;
    float moveXDistance = 5f; //移動速度
    float dushXDistance = 8f; //ダッシュ速度
    float jumpDistance = 20f; //ジャンプ距離
    float sprintDistance = 100f; // スプリントの強さ
    //float sprintX; //スプリント時のY移動量
    //float sprintY; //スプリント時のX移動量
    float moveX; //移動方向の判定X
    float moveY; //移動方向の判定Y
    float memorizedTime = 0f; //ゲーム開始時点からの経過時間を記憶
    float dushRangeTime = 0.5f;
    bool isGrounded = false;
    bool isDashing = false;
    bool isSprint = false;
    bool isAirHold = false;

    void Start()
    {
        GetComponent<Transform>().position = new Vector3(-20.5f, -7.64f, 1f);
    }

    void Update()
    {
        moveX = Input.GetAxisRaw("Horizontal"); //(1, 0, -1)
        moveY = Input.GetAxisRaw("Vertical");　//(1, 0, -1)

        if (Input.GetButtonDown("Sprint")
            && sprintStock > 0)
        {
            switch ((moveX, moveY))
            {
                case (0, 1): // 上
                    transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                    break;
                case (0, -1): // 下
                    transform.rotation = Quaternion.Euler(0f, 0f, 180f);
                    break;
                case (-1, 0): // 左
                    transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                    break;
                case (1, 0): // 右
                    transform.rotation = Quaternion.Euler(0f, 0f, -90f);
                    break;
                case (1, 1): // 右上
                    transform.rotation = Quaternion.Euler(0f, 0f, -45f);
                    break;
                case (-1, 1): // 左上
                    transform.rotation = Quaternion.Euler(0f, 0f, 45f);
                    break;
                case (1, -1): // 右下
                    transform.rotation = Quaternion.Euler(0f, 0f, -135f);
                    break;
                case (-1, -1): // 左下
                    transform.rotation = Quaternion.Euler(0f, 0f, 135f);
                    break;
            }
        }
        else if (moveX > 0)
        {
            transform.localScale = new Vector3(5, 5, 5); // 右向き
        }
        else if (moveX < 0)
        {
            transform.localScale = new Vector3(-5, 5, 5); // 左向き（X反転）
        }

        if (Input.GetButtonDown("Jump")
            && jumpStock > 0)
        {
            animator.Play("PlayerJump");
            isGrounded = false;
        }
        else if (!isGrounded
            && !isSprint
            && !isAirHold
            && rigidbody2D.velocity.y < 0f)
        {
            animator.Play("PlayerFall");
            isGrounded = false;
        }
        else if (isDashing
            && isGrounded)
        {
            animator.Play("PlayerDash");
        }
        else if (isGrounded
            && rigidbody2D.velocity.x != 0f
            && rigidbody2D.velocity.y == 0f)
        {
            animator.Play("PlayerWalk");
        }
        else if (isGrounded
            && !isSprint
            && !isAirHold
            && rigidbody2D.velocity == new Vector2(0, 0))
        {
            animator.Play("PlayerIdle");
        }

        if (!isDashing)
        {
            rigidbody2D.velocity = new Vector2(moveX * moveXDistance, rigidbody2D.velocity.y); //1 × moveXDistance
        }
        else if (!isSprint
                && isDashing)
        {
            rigidbody2D.velocity = new Vector2(moveX * dushXDistance, rigidbody2D.velocity.y); //1 × dushXDistance
        }

        if ((Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.A))//かつAボタンだった場合
            && memorizedTime == 0)
        {
            memorizedTime = Time.time;
        }
        else if ((Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.A))
            && memorizedTime != 0)
        {
            if (Time.time - memorizedTime < dushRangeTime)
            {
                isDashing = true;
            }
            else
            {
                memorizedTime = 0f;
            }
        }
        if (Input.GetButtonDown("Jump")
            && jumpStock > 0)
        {
            rigidbody2D.AddForce(Vector2.up * jumpDistance, ForceMode2D.Impulse);
            jumpStock -= 1;
        }
        if (Input.GetButtonDown("Sprint")
            && !isAirHold
            && sprintStock > 0)
        {
            sprintStock -= 1;
            rigidbody2D.simulated = true;
            isSprint = true;

            animator.Play("PlayerSprint");
            Vector2 sprintDirection = new Vector2(moveX, moveY).normalized; // 入力方向を取得して正規化（スピード統一）
            rigidbody2D.velocity = Vector2.zero; //ベクトルをリセット
            rigidbody2D.gravityScale = 0f; //重力をゼロに
            rigidbody2D.AddForce(sprintDirection * sprintDistance, ForceMode2D.Impulse); //プッシュされてる風の演出
                                                                                                 //Debug.Log(rigidbody2D.velocity);
            StartCoroutine(WaitForZeroGravityCoroutine()); //ヒットストップ後に重力を戻す
        }
        if (Input.GetButtonDown("AirHold")
            && airHoldStock > 0)
        {
            isGrounded = false;
            animator.Play("PlayerSAirHold");
            StartCoroutine(WaitForAnimatorChangeCoroutine(1.1f));
            isAirHold = true;
            rigidbody2D.simulated = false;
            sprintStock = 1;
        }
        else if (Input.GetButtonUp("AirHold")
            && airHoldStock > 0)
        {
            airHoldStock -= 1;
            animator.Play("PlayerLAirHold");
            StartCoroutine(WaitForAirHoldRelease());
        }

        if (rigidbody2D.velocity == Vector2.zero)
        {
            isDashing = false;
        }

        if (Input.GetButtonDown("Death"))
        {
            Debug.Log("Deathが実行された");
            StartCoroutine(healthSystem.DecreaseHealth(1));
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) //collision == 接触した瞬間強制的に返ってくる変数
        {
            isGrounded = true;
            jumpStock = 1;
        }
    }
    IEnumerator WaitForZeroGravityCoroutine()
    {
        yield return new WaitForSeconds(0.05f);
        rigidbody2D.simulated = false;
        rigidbody2D.velocity = Vector2.zero; //ベクトルをリセット
        yield return new WaitForSeconds(0.2f);
        rigidbody2D.simulated = true;
        yield return new WaitForSeconds(0.1f);
        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        rigidbody2D.gravityScale = 5f;
        yield return new WaitForSeconds(0.5f);
        isSprint = false;
    }

    IEnumerator WaitForAnimatorChangeCoroutine(float i)
    {
        yield return new WaitForSeconds(i);
        animator.Play("PlayerMAirHold");
    }
    IEnumerator WaitForAirHoldRelease()
    {
        yield return new WaitForSeconds(0.4f);
        rigidbody2D.simulated = true;
        isAirHold = false;
    }

    IEnumerator WaitForCustomSeconds(float i)
    {
        yield return new WaitForSeconds(i);
    }

    public void RestorationPosition()
    {
        GetComponent<Transform>().position = RespawnSystem.respawnPosition;
    }
}
