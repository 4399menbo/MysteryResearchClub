using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "進度", menuName = "進度/進度", order = 1)]
public class 進度 : ScriptableObject
{
    public 文字翻譯 提示文字;
    public int playerPos = -1;
    public 對話數據 對話數據;
    public 動畫執行 動畫執行;
    // public 生物生成設定 生物生成設定;
    public 生物生成設定[] 生物生成設定s;
    [Header("===============")]

    // public player靜止動作 player靜止動作;

    public 增加進度條件 增加進度條件;
}

// [System.Serializable]
// public class player靜止動作
// {
//     public bool 啟用;
//     public bool 靜止移動;
//     public bool 其他按鍵;
//     public bool 靜止旋轉;
// }

[System.Serializable]
public class 增加進度條件
{
    public bool 動畫結束;
    public bool 對話結束;
    public Vector3 目標位置;
}

[System.Serializable]
public class 動畫data
{
    public float second;
    public string ani_Name;
    public string value;
    public int Type;
}
[System.Serializable]
public class 動畫執行
{
    public 動畫data[] 動畫data;
    public bool 是否播放中;
}