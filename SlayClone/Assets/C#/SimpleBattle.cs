using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleBattle : MonoBehaviour
{
    public GameObject cardPrefab;   // 拖入你的 Card Prefab
    public Transform handArea;      // 一个空物体，放在屏幕下方

    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject card = Instantiate(cardPrefab, handArea);
            card.GetComponent<RectTransform>().anchoredPosition = new Vector2(i * 220, 0);
            SimpleCard sc = card.GetComponent<SimpleCard>();
            sc.damage = Random.Range(3, 10);
            sc.damageText.text = "伤害: " + sc.damage;
        }
    }
}