using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "背包/物品_特殊武器")]
public class 特殊武器 : ItemData
{
    public GameObject 手持prefab;
    public float 冷卻秒數;

    // public void Use()
    // {
    //     GameSystem.gameSystem.手持系統.Use();
    // }
}
