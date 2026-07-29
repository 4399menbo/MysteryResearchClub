using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class language : MonoBehaviour
{
    public int 當前語言;


    public string 生成文字(文字翻譯 文字翻譯)
    {
        //中文
        if (當前語言 == 0)
        {
            return 文字翻譯.中文;
        }
        //英文
        else if (當前語言 == 1)
        {
            return 文字翻譯.英文;
        }
        //日文
        else
        {
            return 文字翻譯.日文;
        }

    }

    public void 更換語言(int i)
    {
        當前語言 = i;
    }

}



[System.Serializable]
public class 文字翻譯
{
    public string 中文;
    public string 英文;
    public string 日文;
}

