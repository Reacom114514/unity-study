using System.Collections;
using System.Collections.Generic;
using UnityEditor.Networking.PlayerConnection;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    // 状态枚举
    public enum EnemyState
    {
        Idle,
        Chase,
        Attack,
        Hurt,
        Death
    }
    public EnemyConfigSO config;
    public EnemyState currentState = EnemyState.Chase;

    private SpriteRenderer spr;
    private Animator anim;
    private ScoreManager scoreManager;
    private Transform player;
    private Rigidbody2D rb;
    private Collider2D col;

    public int currentHealth;
    public int currentDamage;
    public float currentSpeed;
    public int currentScore;
    public float currentAttackRange;

    void Start()
    {
        currentHealth=config.Health;
        currentDamage=config.Damage;
        currentSpeed = config.Speed;
        currentScore= config.Score;
        currentAttackRange=config.AttackRange;

        spr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        scoreManager = FindObjectOfType<ScoreManager>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        anim.SetBool("isMoving", false);
    }

    void Update()
    {
        switch (currentState)
        {
            case EnemyState.Chase:
                ChaseUpdate();
                break;
                // 其他状态由动画事件或者协程触发切换
        }
    }

    void ChaseUpdate()
    {
        if (player == null) return;

        anim.SetBool("isMoving", true);
        Vector2 direction = (player.position - transform.position).normalized;
        rb.velocity = direction * currentSpeed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (currentState == EnemyState.Death) return;
        if (!other.CompareTag("Player")) return;

        // 进入攻击状态
        SwitchState(EnemyState.Attack);
    }

    // 动画事件——攻击命中帧调用这个
    public void AnimationEvent_Attack()
    {
        if (currentState != EnemyState.Attack) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position,currentAttackRange);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                IDamageable damageable = hit.GetComponent<IDamageable>();
                if (damageable != null) damageable.TakeDamage(currentDamage);
            }
        }
    }

    // 动画事件——攻击动画播完调用这个
    public void AnimationEvent_AttackEnd()
    {
        if (currentState == EnemyState.Death) return;
        SwitchState(EnemyState.Chase);
    }

    // 动画事件——受伤动画播完调用这个
    public void AnimationEvent_HurtEnd()
    {
        if (currentState == EnemyState.Death) return;
        SwitchState(EnemyState.Chase);
    }

    public void TakeDamage(int damage)
    {
        if (currentState == EnemyState.Death) return;

        currentHealth -= damage;
        Debug.Log("受伤了");

        if (currentState == EnemyState.Attack)
        {
            // 攻击中：只闪红，不切换状态
            StartCoroutine(FlashRed());  // 闪烁协程
                                         // 攻击动画继续播
        }
        else
        {
            // 其他状态：正常播放 Hurt 动画
            SwitchState(EnemyState.Hurt);
        }

        if (currentHealth <= 0)
        {
            // 死亡直接中断所有动画
            SwitchState(EnemyState.Death);
        }
    }

    private IEnumerator FlashRed()
    {
        spr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spr.color = Color.white;
    }



    void SwitchState(EnemyState newState)
    {
        // 退出当前状态
        switch (currentState)
        {
            case EnemyState.Chase:
                rb.velocity = Vector2.zero;
                break;
        }

        currentState = newState;

        // 进入新状态
        switch (newState)
        {
            case EnemyState.Chase:
                anim.SetBool("isMoving", true);
                break;

            case EnemyState.Attack:
                rb.velocity = Vector2.zero;
                anim.SetBool("isMoving", false);
                anim.SetTrigger("attack");
                break;

            case EnemyState.Hurt:
                rb.velocity = Vector2.zero;
                anim.SetBool("isMoving", false);
                anim.SetTrigger("hit");
                break;

            case EnemyState.Death:
                rb.velocity = Vector2.zero;
                anim.SetBool("isMoving", false);
                anim.SetTrigger("die");
                col.enabled = false;
                Destroy(gameObject, 2f);
                break;
        }
    }
}

