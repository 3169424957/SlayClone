using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SimpleCard : MonoBehaviour
{
    public int damage = 6;
    public TMP_Text damageText;   // 在 Inspector 中把卡牌上的 Text 拖进来

    void Start()
    {
        damageText.text = "伤害: " + damage;
    }

    public void OnCardClicked()
    {
        damage += 1;
        damageText.text = "伤害: " + damage;
        Debug.Log("当前伤害: " + damage);
    }

    public void DestroyCard()
    {
        Destroy(gameObject);
    }
}