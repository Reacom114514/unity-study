using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;

public class EmperorBehavior : MonoBehaviour,IDamageable
{
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -5f;
    public float maxY = 5f;
    
    public float speed = 5f;
    private Rigidbody2D rb;
    public float highspeed = 8f;
    public float lowSpeed = 2f;
    public int maxHealth = 100; 
    private int currentHealth; 
    private bool isInvincible = false;
    public float invincibleDuration = 1f;
    // Start is called before the first frame update
    public void OnTriggerEnter2D(Collider2D other)
    {
        
        ICollectable collectable=other.GetComponent<ICollectable>();
        if(collectable!=null)
        {
          
            collectable.OnCollected(gameObject);
        }
        
    }
    public void TakeDamage(int damage)
    {
        if (isInvincible == true) return;
        else
        {
            currentHealth -= damage;
            Debug.Log("currentHealth:" + currentHealth);
        }
        if (currentHealth < 0) {
            Debug.Log("GameOver");

        }
        StartCoroutine(InvincibilityCoroutine());
    }
        private IEnumerator InvincibilityCoroutine()
        {
            isInvincible = true;
            yield return new WaitForSeconds(invincibleDuration);
            isInvincible = false;
        }
    



    void Start()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        Debug.Log("ÎÒÊÇ»ÊµÛ");
        Debug.Log("ÑªÁ¿:"+currentHealth);
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.isGamePlaying) return;
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        Vector2 movement = new Vector2(moveX, moveY);
        bool high=Input.GetKey(KeyCode.LeftShift);
        bool low=Input.GetKey(KeyCode.LeftControl);
        if (high && low)
        {
            speed = lowSpeed;
        }
        else if (low)
        {
            speed = lowSpeed;
        }
        else if (high)
        {
            speed = highspeed;
        }
        else speed = 5f;
            rb.velocity = movement * speed;
        Vector3 pos=transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y=Mathf.Clamp(pos.y, minY, maxY);
        transform.position=pos;
        anim.SetFloat("Speed", new Vector2(moveX, moveY).magnitude);
        if (moveX != 0) spriteRenderer.flipX = moveX < 0;
    }
}
