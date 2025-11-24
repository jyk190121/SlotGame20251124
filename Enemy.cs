using UnityEngine;
using UnityEngine.UI;

//[RequireComponent(typeof(Image))]
public class Enemy : MonoBehaviour
{
    public Image hpBar;
    public Image shildBar;
    
    public float hp;       //체력
    public float maxHp;    //최대체력
    public float shild;    //방어도
    public float maxSh;    //최대바엉도
    public float att1;     //물리공격력
    public float att2;     //마법공겨력
    public bool death;
    public Animator animator;

    public void HpShildSet()
    {
        maxHp = 1000;
        maxSh = 1000;
        hp = 1000;
        shild = 1000;
        att1 = 0;
        att2 = 0;

        hpBar.fillAmount = hp / maxHp;
        shildBar.fillAmount = shild / maxSh;
        death = false;
    }

    //업데이트 설정
    public void UpdateHpShildSet()
    {
        AnimDamage();
        hpBar.fillAmount = hp / maxHp;
        shildBar.fillAmount = shild / maxSh;


    }

    public void AnimDamage()
    {
        Animator animator = GetComponentInChildren<Animator>();
        animator.SetTrigger("Damage");
    }

    public void Attack()
    {
        Animator animator = GetComponentInChildren<Animator>();
        animator.SetTrigger("AttackTrigger");

        //10~99 물공
        int r = Random.Range(10, 100);
        att1 = r;
    }

    public void SpecialAttack()
    {
        Animator animator = GetComponentInChildren<Animator>();
        animator.SetTrigger("SpecialATrigger");

        //60~90 마공
        int r = Random.Range(60, 91);
        att2 = r;
    }
    public void ShildRecover()
    {
        Animator animator = GetComponentInChildren<Animator>();
        animator.SetTrigger("TalkTrigger");
    }

    public void Healing()
    {
        Animator animator = GetComponentInChildren<Animator>();
        animator.SetTrigger("TalkTrigger");
    }

    public void Stuned()
    {
        Animator animator = GetComponentInChildren<Animator>();
        animator.SetTrigger("StunedTrigger");
    }

    public void Death()
    { 
        Animator animator = GetComponentInChildren<Animator>();
        animator.SetBool("DeathBool" , death);
    }
}
