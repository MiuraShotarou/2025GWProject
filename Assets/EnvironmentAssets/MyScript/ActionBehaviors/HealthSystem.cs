using UnityEngine;
using System.Collections;
using System.Linq;
using static UnityEngine.GraphicsBuffer;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] GameObject deathTarget;
    [SerializeField] RespawnReadying respawnReadying;
    [SerializeField] Animator animator;

    BasePlayerMove basePlayerMove;
    Rigidbody2D rigidbody2D;
    public int health = 1;
    private int maxHealth;

    private int playerNumber;

    private void Start()
    {
        rigidbody2D = deathTarget.GetComponent<Rigidbody2D>();
        basePlayerMove = deathTarget.GetComponent<BasePlayerMove>();
    }

    public IEnumerator DecreaseHealth(int amount)
    {
        if (amount > 0)
        {
            health -= amount;
        }

        if (health <= 0)
        {
            
            animator.Play("PlayerDeath");
            basePlayerMove.enabled = false;//‚Ç‚¤‚Å‚à—Ç‚¢‚©‚à
            yield return new WaitForSeconds(0.01f);
            rigidbody2D.simulated = false;

            yield return new WaitForSeconds(0.24f);
            rigidbody2D.simulated = false;

            yield return new WaitForSeconds(1.2f);
            StartCoroutine(respawnReadying.WaitForRespawnReadying());
            //audioSource.PlayOneShot(dethSE);
            foreach (var restoration in Resources.FindObjectsOfTypeAll<MonoBehaviour>().OfType<IRestorationPositionProvider>())
            {
                restoration.RestorationPosition();
            }
            foreach (var restoration in Resources.FindObjectsOfTypeAll<MonoBehaviour>().OfType<IRestorationColorProvider>())
            {
                restoration.RestorationColor();
            }
            foreach (var restoration in Resources.FindObjectsOfTypeAll<MonoBehaviour>().OfType<IRestorationSetActiveProvider>())
            {
                restoration.RestorationSetActive();
            }
            deathTarget.GetComponent<Transform>().position = RespawnSystem.respawnPosition;
            deathTarget.GetComponent<SpriteRenderer>().color = Color.white;
            animator.Play("PlayerRespawn");
            foreach (var changeColor in FindObjectsOfType<ChangeColor>())
            {
                changeColor.sprintStock = 1;
                changeColor.airHoldStock = 1;
                StartCoroutine(changeColor.WaitForWhiteColorChangeCoroutine(0f));
            }

            yield return new WaitForSeconds(0.51f);
            BasePlayerMove.sprintStock = 1;
            BasePlayerMove.airHoldStock = 1;
            health = 1;
            rigidbody2D.simulated = true;
            basePlayerMove.enabled = true;
        }
    }
}
