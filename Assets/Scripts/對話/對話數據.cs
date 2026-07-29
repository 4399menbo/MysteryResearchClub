using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
[CreateAssetMenu(fileName = "對話數據", menuName = "對話/對話數據", order = 1)]
public class 對話數據 : ScriptableObject
{
    // Start is called before the first frame update
    [Header("劇本")]
    [SerializeField] TextAsset TextFile;
    public 文本 劇本;


    [ContextMenu("點我設定")]
    private void set()
    {
        劇本.列表.Clear();


        if (TextFile != null)
        {
            所有資料 所有資料 = JsonUtility.FromJson<所有資料>(TextFile.text);

            int 當前索引 = 0;

            foreach (var item in 所有資料.匯出json)
            {
                對話文本 文本 = new 對話文本();

                文本._name = new 文字翻譯();
                文本._name.中文 = item._name[0];
                文本._name.英文 = item._name[1];
                文本._name.日文 = item._name[2];

                文本.whoTalk = item._whoTalk;

                文本._selectJson = new 選項文本[item._selectJson.Length];

                for (int i = 0; i < 文本._selectJson.Length; i++)
                {
                    文本._selectJson[i] = new 選項文本();
                    文本._selectJson[i]._event = item._selectJson[i]._event;
                    var 劇本 = Resources.Load<對話數據>("talkDatas/對話數據/" + item._selectJson[i]._interface);
                    文本._selectJson[i]._interface = 劇本;
                    文本._selectJson[i]._talk = new 文字翻譯();
                    文本._selectJson[i]._talk.中文 = item._selectJson[i]._talk[0];
                    文本._selectJson[i]._talk.英文 = item._selectJson[i]._talk[1];
                    文本._selectJson[i]._talk.日文 = item._selectJson[i]._talk[2];
                }

                文本._Talk = new 文字翻譯();
                文本._Talk.中文 = item._Talk[0];
                文本._Talk.英文 = item._Talk[1];
                文本._Talk.日文 = item._Talk[2];

                文本.動畫data = new 動畫data[item._eventJson.Length];
                for (int i = 0; i < 文本.動畫data.Length; i++)
                {
                    文本.動畫data[i] = new 動畫data();
                    文本.動畫data[i].ani_Name = item._eventJson[i].ani_Name;
                    文本.動畫data[i].second = item._eventJson[i].second;
                    文本.動畫data[i].Type = item._eventJson[i].Type;
                    文本.動畫data[i].value = item._eventJson[i].value;
                }


                劇本.列表.Add(文本);
                當前索引++;
            }
        }
    }
}

[System.Serializable]
public class 文本
{
    public List<對話文本> 列表;
}

[System.Serializable]
public class 對話文本
{
    public 文字翻譯 _name;
    public 選項文本[] _selectJson;
    public 文字翻譯 _Talk;
    public 動畫data[] 動畫data;
    public int whoTalk;
}

[System.Serializable]
public class 選項文本
{
    public int _event;
    public 對話數據 _interface;
    public 文字翻譯 _talk;
}

#region  載入
[System.Serializable]
public class 所有資料
{
    public 匯出json[] 匯出json;
}

[System.Serializable]
public class 匯出json
{

    public string[] _name;

    public selectJson[] _selectJson;
    public string[] _Talk;
    //改成動畫事件
    public 動畫data[] _eventJson;
    //改成判斷npc動作
    public int _whoTalk;
}


[System.Serializable]
public class selectJson
{
    public int _event;
    public string _interface;
    public string[] _talk;
}

#endregion