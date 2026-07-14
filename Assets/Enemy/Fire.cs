using System.Collections;
using UnityEngine;

public class Fire : MonoBehaviour
{
    private bool isBurning = false;
    public int BurnTime = 3;
    public int FireDamage = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isBurning)
        {
            IDamageable player = other.GetComponent<IDamageable>();
            if (player != null)
            {
                StartCoroutine(BurnPlayer(player));
            }
        }
    }

    private IEnumerator BurnPlayer(IDamageable player)
    {
        isBurning = true;
        for (int i = 0; i < BurnTime; i++)
        {
            player?.TakeDamage(FireDamage);
            yield return new WaitForSeconds(1f);
        }
        isBurning = false;
    }
}