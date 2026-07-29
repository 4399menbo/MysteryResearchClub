using UnityEngine;

[CreateAssetMenu(menuName = "背包/物品_文件")]
public class 文件 : ItemData
{
    public Sprite cover;
    public Page[] pages;
}

[System.Serializable]
public class Page
{
    public 文字翻譯 text;

    public Sprite image;
}