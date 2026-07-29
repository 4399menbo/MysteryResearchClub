using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class talkSystem : MonoBehaviour
{

    [SerializeField] newText peopleName;
    [SerializeField] newText talk;
    //[SerializeField] Image[] peopleIcon = new Image[2];
    public Transform 對話框;
    [SerializeField] Transform selectTransform;
    [SerializeField] Transform nextPanel;
    List<對話文本> 當前文本;

    public bool 劇情進行中 = false;
    bool 對話進行中 = false;
    動畫執行 動畫執行 = new 動畫執行();

    public int index = 0;

    public RectTransform arrow;

    public Animator[] TalkNpc;

    public void set對話(對話數據 對話數據)
    {
        // if (劇情進行中)
        // {
        //     return;
        // }
        // 對話.gameObject.SetActive(true);

        List<對話文本> 文本 = 對話數據.劇本.列表;


        當前文本 = 文本;
        劇情進行中 = true;
        index = 0;

        GameSystem.gameSystem.主UI.主UIcanvas.gameObject.SetActive(false);
        StartCoroutine(talking());
    }

    public void next()
    {
        if (劇情進行中)
        {
            if (對話進行中 || 動畫執行.是否播放中)
            {

            }
            else
            {
                StartCoroutine(talking());
            }
        }
    }


    IEnumerator talking()
    {
        if (index >= 當前文本.Count)
        {



            劇情進行中 = false;
            GameSystem.gameSystem.PanelSystem.強制關閉對話();
            GameSystem.gameSystem.主UI.主UIcanvas.gameObject.SetActive(true);
        }
        else
        {
            string currentName = 當前文本[index]._name.中文;
            for (int i = 0; i < TalkNpc.Length; i++)
            {
                if (currentName == TalkNpc[i].gameObject.name)
                {
                    TalkNpc[i].SetTrigger(當前文本[index].whoTalk.ToString());
                    break;
                }
            }


            對話進行中 = true;
            peopleName.text = GameSystem.gameSystem.language.生成文字(當前文本[index]._name);

            //名字
            if (currentName != "none")
            {
                if (currentName == "我")
                {
                    peopleName.color = Color.green;
                }
                else
                {

                    peopleName.color = Color.yellow;
                }

                peopleName.transform.gameObject.SetActive(true);
            }
            else
            {
                peopleName.transform.gameObject.SetActive(false);
            }
            //


            //


            //有選項的
            if (index == 當前文本.Count - 1)
            {
                var branch = 當前文本[index]._selectJson;
                if (branch.Length > 0)
                {
                    opneSelectPanel();

                    for (int i = 0; i < branch.Length; i++)
                    {
                        var endIndex = branch[i];

                        var selectItemBtn = selectTransform.GetChild(i).GetComponent<Button>();
                        selectItemBtn.onClick.RemoveAllListeners();
                        selectItemBtn.onClick.AddListener(() => branchEvent(endIndex));
                        selectTransform.GetChild(i).gameObject.SetActive(true);
                        selectTransform.GetChild(i).GetComponent<Text>().text = GameSystem.gameSystem.language.生成文字(endIndex._talk);

                    }
                }
            }

            //動畫
            if (當前文本[index].動畫data.Length > 0)
            {
                動畫執行.動畫data = 當前文本[index].動畫data;
                動畫執行.是否播放中 = true;

                StartCoroutine(
                    GameSystem.gameSystem.AniController.動畫執行(動畫執行)
                );

            }
            //

            talk.text = "";

            var tempString = GameSystem.gameSystem.language.生成文字(當前文本[index]._Talk);

            if (GameSystem.gameSystem.language.當前語言 == 0 || GameSystem.gameSystem.language.當前語言 == 2)
            {
                for (int i = 0; i < tempString.Length; i++)
                {
                    talk.text += tempString[i];
                    yield return new WaitForSeconds(0.02f);
                }
            }
            else
            {
                var list = tempString.Split(' ');
                for (int i = 0; i < list.Length; i++)
                {
                    talk.text += list[i];
                    if (i < list.Length - 2)
                    {
                        talk.text += " ";
                    }
                    yield return new WaitForSeconds(0.04f);
                }
            }


            talk.text = tempString;

            index++;

            對話進行中 = false;
        }
    }

    // IEnumerator 動畫執行(動畫data[] ani)
    // {
    //     var animator = GameSystem.gameSystem.AniController.總動畫;

    //     float waitTime = 0f;

    //     for (int i = 0; i < ani.Length; i++)
    //     {
    //         // Type==1 表示開始新的一組
    //         if (ani[i].Type == 1 && i != 0)
    //         {
    //             if (waitTime > 0)
    //                 yield return new WaitForSeconds(waitTime);

    //             waitTime = 0f;
    //         }

    //         string[] data = ani[i].ani_Name.Split('/');
    //         if (data.Length > 1)
    //         {
    //             animator.SendMessage(data[0], data[1]);
    //         }
    //         else
    //         {
    //             animator.SendMessage(data[0]);
    //         }

    //         if (ani[i].second > waitTime)
    //             waitTime = ani[i].second;
    //     }

    //     // 最後一組
    //     if (waitTime > 0)
    //         yield return new WaitForSeconds(waitTime);

    //     動畫進行中 = false;
    // }


    #region 選項處理


    public void Select(RectTransform target)
    {
        arrow.gameObject.SetActive(true);
        arrow.position =
            new Vector3(arrow.transform.position.x, target.position.y + 0, target.position.z + 0);
    }


    void opneSelectPanel()
    {
        //把ui大小歸0
        float tempSize = selectTransform.localScale.x;
        selectTransform.localScale = Vector3.zero;
        //
        selectTransform.gameObject.SetActive(true);
        nextPanel.gameObject.SetActive(false);

        //動畫處理+關閉互動
        // 關閉UI互動
        GameSystem.gameSystem.開關UI互動(selectTransform, false);

        selectTransform.DOScale(tempSize, 0.1f).OnComplete(() =>
        {
            // 開UI互動
            GameSystem.gameSystem.開關UI互動(selectTransform, true);
        });
    }

    public void branchEvent(選項文本 _selectJson)
    {
        closeSelect();
        switch (_selectJson._event)
        {
            case 0:
                // 繼續
                next();
                break;
            case 1:
                set對話(_selectJson._interface);
                break;
            case 2:

                break;
        }
    }

    public void closeSelect()
    {
        // 關閉UI互動
        GameSystem.gameSystem.開關UI互動(selectTransform, false);

        selectTransform.DOScale(0, 0.1f)
    .OnComplete(() =>
    {
        //無動畫時保留
        selectTransform.gameObject.SetActive(false);
        nextPanel.gameObject.SetActive(true);

        for (int i = 0; i < selectTransform.childCount; i++)
        {
            selectTransform.GetChild(i).gameObject.SetActive(false);
        }
    });
    }

    #endregion


}
