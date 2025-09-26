using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnReadying : MonoBehaviour
{
    public IEnumerator WaitForRespawnReadying()
    {
        //GetComponent<SpriteRenderer>().color = new Color (0, 255, 255, 255);
        //Debug.Log("RespawnReadying‚Í‚«‚¿‚ñ‚ÆŒÄ‚Î‚ê‚Ä‚¢‚éB");
        yield return new WaitForSeconds(1f);
        GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
    }
}
