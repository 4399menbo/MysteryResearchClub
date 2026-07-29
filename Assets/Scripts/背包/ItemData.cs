using UnityEngine;

public abstract class ItemData : ScriptableObject
{
    [Header("唯一識別，不要修改")]
    public string key;

    public 文字翻譯 itemName;

    public Sprite icon;


    public 文字翻譯 description;

    public bool IsDocument => this is 文件;

    public bool IsTool => this is 道具;
    public bool IsArms => this is 特殊武器;
    public bool IsCraftItem => this is CraftItem;
    public 道具 Tool => this as 道具;
    public 文件 Document => this as 文件;
    public 特殊武器 Arms => this as 特殊武器;
    public CraftItem 合成表 => this as CraftItem;
}