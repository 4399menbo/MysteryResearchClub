using UnityEngine;

[CreateAssetMenu(menuName = "背包/物品_道具")]
public class 道具 : ItemData
{
    public bool stackable;

    public int maxStack = 1;

    public GameObject worldPrefab;
}