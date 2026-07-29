using UnityEngine;

[CreateAssetMenu(menuName = "背包/物品_合成")]
public class CraftItem : ItemData
{
    // public string key;
    public ItemAmount[] materials;
    public ItemAmount result;
}

[System.Serializable]
public class ItemAmount
{
    public ItemData item;
    public int count;
}