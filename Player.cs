using TMPro;
using UnityEngine;
using UnityEngine.UI;

//[RequireComponent(typeof(TextMeshPro))]
//[RequireComponent(typeof(Image))]
public class Player : MonoBehaviour
{

    public Image hpBar;
    public Image shildBar;
    public TextMeshProUGUI hpBarTxt;
    public TextMeshProUGUI shildBarTxt;

    //독데미지 누적 업데이트
    public TextMeshProUGUI poisonTxt;

    public float hp;       //체력
    public float maxHp;    //최대체력
    public float shild;    //방어도
    public float maxSh;    //최대방어도
    public float att1;     //물리공격력
    public float att2;     //마법공겨력
    public float poison;   //독 누적데미지
    public int gold;

    //초기설정
    public void HpShildSet()
    {
        maxHp = 100;
        maxSh = 100;
        hp = 100;
        shild = 0;
        att1 = 0;
        att2 = 0;
        gold = 0;
        poison = 0;

        UpdateHpShildSet();
        UpdatePosion();
    }

    //업데이트 설정
    public void UpdateHpShildSet()
    {
        hpBarTxt.text = "♥ " + hp.ToString();
        shildBarTxt.text = "ⓞ " + shild.ToString();

        hpBar.fillAmount = hp / maxHp;
        shildBar.fillAmount = shild / maxSh;
    }

    public void UpdatePosion()
    {
        poisonTxt.text = poison.ToString();
    }

}