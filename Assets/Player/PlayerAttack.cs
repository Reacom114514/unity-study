using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private Animator anim;
    [SerializeField] float attackRange = 1.5f;
    [SerializeField] int attackDamage = 20;
    [SerializeField] float attackCooldown = 0.5f;
    [SerializeField] LayerMask enemyLayer;
    bool canAttack = true;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(GameManager.isGamePlaying==true)
        {
            if(Input.GetMouseButtonDown(0)&&canAttack==true)
            {
                Attack();
                Debug.Log("¹¥»÷ÁË");
            }
        }
    }
    private void Attack()
    {
        if (!canAttack) return;
        anim.SetTrigger("Attack");
        canAttack = false;
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);
        foreach (Collider2D enemyColl in enemies)
        {
            IDamageable damageable = enemyColl.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(attackDamage);
            }
        }
        StartCoroutine(AttackCooldownCoroutine());
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
    private IEnumerator AttackCooldownCoroutine()
    {
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

}
