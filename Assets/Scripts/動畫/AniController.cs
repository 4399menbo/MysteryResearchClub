using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class AniController : MonoBehaviour
{
    // Start is called before the first frame update
    public Animator 總動畫;
    [SerializeField] 對話動畫UI 對話動畫UI;
    [SerializeField] Interactable[] interactable;
    // [SerializeField] Transform[] 追蹤目標位置;

    public IEnumerator 動畫執行(動畫執行 動畫執行)
    {
        動畫data[] ani = 動畫執行.動畫data;
        var animator = GameSystem.gameSystem.AniController.總動畫;

        float waitTime = 0f;

        for (int i = 0; i < ani.Length; i++)
        {
            // Type==1 表示開始新的一組
            if (ani[i].Type == 1 && i != 0)
            {
                if (waitTime > 0)
                    yield return new WaitForSeconds(waitTime);

                waitTime = 0f;
            }

            // string[] data = ani[i].ani_Name.Split('/');
            if (ani[i].value == "")
            {
                animator.SendMessage(ani[i].ani_Name);
            }
            else
            {
                animator.SendMessage(ani[i].ani_Name, ani[i].value);
            }

            // if (data.Length > 1)
            // {
            //     animator.SendMessage(data[0], data[1]);
            // }
            // else
            // {
            //     animator.SendMessage(data[0]);
            // }

            if (ani[i].second > waitTime)
                waitTime = ani[i].second;
        }

        // 最後一組
        if (waitTime > 0)
            yield return new WaitForSeconds(waitTime);

        動畫執行.是否播放中 = false;
    }
    #region 對話框
    public void 對話框切換黑背模式()
    {
        對話動畫UI.對話框初始位置.parent.gameObject.SetActive(true);
        Transform 對話框 = GameSystem.gameSystem.talkSystem.對話框;
        對話框.GetComponent<Image>().color = new Color(0, 0, 0, 0);
        對話框.position = 對話動畫UI.對話框黑背模式位置.position;
    }

    public void 對話框切換正常模式()
    {
        Transform 對話框 = GameSystem.gameSystem.talkSystem.對話框;
        對話框.GetComponent<Image>().color = new Color(1, 1, 1, 0.7f);
        對話框.position = 對話動畫UI.對話框初始位置.position;


        對話動畫UI.對話框初始位置.parent.gameObject.GetComponent<Image>().DOFade(0f, 1f).OnComplete(() =>
        {
            對話動畫UI.對話框初始位置.parent.gameObject.SetActive(false);
        }); // 1 秒淡出
    }
    #endregion
    public void 加進度()
    {
        print("加進度");
        遊戲進度.current進度++;
    }

    public void 互動(string s)
    {
        for (int i = 0; i < GameSystem.gameSystem.互動Parent.childCount; i++)
        {
            if (GameSystem.gameSystem.互動Parent.GetChild(i).name == s)
            {
                GameSystem.gameSystem.互動Parent.GetChild(i).GetComponent<Interactable>().開啟互動();
                break;
            }
        }
    }


    #region NPC處理
    List<生物> currentNpc(string npcName)
    {
        List<生物> 生物 = new List<生物>();
        for (int i = 0; i < GameSystem.gameSystem.NpcParent.childCount; i++)
        {
            生物 _生物 = GameSystem.gameSystem.NpcParent.GetChild(i).GetComponent<生物>();
            if (_生物.生物名 == npcName)
            {
                生物.Add(_生物);
                // return GameSystem.gameSystem.NpcParent.GetChild(i);
            }
        }

        return 生物;
    }

    List<生物> current生物(string npcName)
    {
        List<生物> 生物 = new List<生物>();
        for (int i = 0; i < GameSystem.gameSystem.生物總管.生物Parent.childCount; i++)
        {
            生物 _生物 = GameSystem.gameSystem.生物總管.生物Parent.GetChild(i).GetComponent<生物>();
            if (_生物.生物名 == npcName)
            {
                生物.Add(_生物);
                // return GameSystem.gameSystem.NpcParent.GetChild(i);
            }
        }

        return 生物;
    }

    void 行動路線(string key)
    {
        string[] data = key.Split('/');

        List<生物> npcs = currentNpc(data[0]);

        for (int i = 0; i < npcs.Count; i++)
        {
            npcs[i].SetPath(int.Parse(data[1]));
        }
    }

    void 朝向(string npcName)
    {
        List<生物> npcs = currentNpc(npcName);

        for (int i = 0; i < npcs.Count; i++)
        {
            Vector3 dir = GameSystem.gameSystem.player.transform.position - npcs[i].transform.position;
            dir.y = 0;

            if (dir.sqrMagnitude > 0.001f)
            {
                npcs[i].transform.rotation = Quaternion.LookRotation(dir);
            }
        }
    }

    void 追蹤目標(string key)
    {
        string[] data = key.Split('/');
        List<生物> 攻擊者 = current生物(data[0]);

        for (int i = 0; i < 攻擊者.Count; i++)
        {
            攻擊者[i].StartAttack(
                GameSystem.gameSystem.生物總管.獲得目標(data[1])
            // 追蹤目標位置[int.Parse(data[1])]
            );
            // currentNpc(data[0]).GetComponent<生物>().SetPath(int.Parse(data[1]));
        }
    }
    #endregion


    // #region part1
    // public void 開局動畫()
    // {
    //     對話框切換黑背模式();
    //     互動("椅子");
    // }

    // public void 開局動畫結束()
    // {
    //     對話框切換正常模式();
    // }

    // public void 和高立戴對話開始()
    // {
    //     朝向("高立戴");
    //     加進度();
    // }

    // public void 和高立戴對話結束()
    // {
    //     行動路線("高立戴", 0);
    // }

    // #endregion
}

[System.Serializable]
public class 對話動畫UI
{
    public Transform 對話框初始位置;
    public Transform 對話框黑背模式位置;
}