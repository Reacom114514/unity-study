using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 复习 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    /*
   这里玩家受伤
    bool isHurt=true；
    触发协程StartCoroutine(InvincibilityCoroutine())；  
    IEnumerator InvincibilityCoroutine()
    {
        yield return new WaitForSecounds(1s);
        is Hurt=ture;// 请补全代码，实现无敌1秒
    }


    先获取接口IDamageable
    void OnTriggerEnter2D(Collider2D other)
{
    IDamageable damageable = other.GetComponent<IDamageable>();
    
                damageable.TakeDamage(20);
    
    // 请补全代码，如果 other 实现了 IDamageable，则造成 20 伤害
}

    void Start()
{
    ScoreManager sm = FindObjectOfType<ScoreManager>();
    // 订阅事件
    _________________________scoreManager.OnScoreChanged += UpdateScoreText;
     
}

void OnDestroy()
{
    _________________________scoreManager.OnScoreChanged -= UpdateScoreText;
}

    设计问题：
    做一个预制体FIRE，给它放上box collider2d 勾选is trigger，
    写一个fire脚本，
    public int FireTimes=3;在这里以后可以调整火焰伤害次数
    public int FireDamage=10;在这里以后可以调整火焰伤害数值
    Infireing接口，玩家调用接口，碰到火焰后，fire.cs触发OnTriggerEnter2D(Collider2D other)
    IsFireing=true;
   
    玩家写一个TakeFireDamage，
    写受伤逻辑

    火焰伤害触发结束后再触发无敌帧；
    */
    // Update is called once per frame
    void Update()
    {
        
    }
}
//yield return new WaitForSeconds(1f);在协程里会等1秒再执行接下来的代码，在普通代码里会读秒但是不会停下来；
//2不太清楚
//3两个变量指向同一个内存，他们互相影响，如果有两个对象，这两个变量先后变化的时间可能不一样，就算初始化了后续也会有各种问题，（这个我不太清楚）
//不加event的话外部能做除了+=和-=以外的运算，破坏委托的封装，可能会有影响