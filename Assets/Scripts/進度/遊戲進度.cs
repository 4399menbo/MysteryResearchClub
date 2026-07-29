using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class 遊戲進度 : MonoBehaviour
{

    public static int current進度;
    // public static player靜止動作 player靜止動作;
    public int temp進度 = -1;

    [SerializeField] List<進度> 進度list;
    [SerializeField] Text 提示;
    // [SerializeField] Transform 目標位置;

    [SerializeField] Transform[] playerPos;

    public static bool load;
    int 初始進度;
    // public Transform End;

    private void Start()
    {
        if (load == false || PlayerPrefs.GetString("GameData", "") == "")
        {
            current進度 = 0;
        }
        else
        {
        }
        初始進度 = current進度;
    }

    public void Run()
    {
        if (current進度 >= 進度list.Count)
        {
            // End.gameObject.SetActive(true);
            return;
        }
        // print("current進度=" + current進度 + "/temp進度=" + temp進度);
        if (temp進度 != current進度)
        {
            temp進度 = current進度;

            init();
        }
        else
        {
            run();
        }
    }

    void init()
    {
        進度 進度 = 進度list[current進度];

        // if (進度.提示文字.中文 != "")
        // {
        提示.text = GameSystem.gameSystem.language.生成文字(進度.提示文字);

        // }


        // if (進度.playerPos >= 0)
        // {
        //     GameSystem.gameSystem.player.controller.enabled = false;
        //     GameSystem.gameSystem.player.transform.position = playerPos[進度.playerPos].transform.position;
        //     GameSystem.gameSystem.player.transform.eulerAngles = new Vector3(GameSystem.gameSystem.player.transform.eulerAngles.x, playerPos[進度.playerPos].transform.eulerAngles.y, GameSystem.gameSystem.player.transform.eulerAngles.z);
        //     GameSystem.gameSystem.player.playerCamera.transform.eulerAngles = new Vector3(playerPos[進度.playerPos].transform.eulerAngles.x, GameSystem.gameSystem.player.playerCamera.transform.eulerAngles.y, GameSystem.gameSystem.player.playerCamera.transform.eulerAngles.z);
        //     GameSystem.gameSystem.player.controller.enabled = true;
        // }




        if (進度.對話數據 != null)
        {
            GameSystem.gameSystem.PanelSystem.強制開啟對話(進度list[current進度].對話數據);
        }


        if (進度.動畫執行.動畫data.Length > 0)
        {
            // GameSystem.gameSystem.AniController.總動畫.SendMessage(進度.動畫data.ani_Name);
            進度.動畫執行.是否播放中 = true;
            StartCoroutine(
               GameSystem.gameSystem.AniController.動畫執行(進度.動畫執行)
            );
        }

        if (進度.生物生成設定s.Length > 0)
        {
            for (int i = 0; i < 進度.生物生成設定s.Length; i++)
            {
                GameSystem.gameSystem.生物總管.生成生物(進度.生物生成設定s[i]);
            }

        }

        // if (進度.增加進度條件.目標位置 != Vector3.zero)
        // {
        //     目標位置.gameObject.SetActive(true);
        //     目標位置.transform.position = 進度.增加進度條件.目標位置;
        // }
        // else
        // {
        //     目標位置.gameObject.SetActive(false);
        // }



        // player靜止動作 = 進度.player靜止動作;

    }





    void run()
    {
        進度 進度 = 進度list[current進度];

        if (進度.增加進度條件.對話結束)
        {
            if (GameSystem.gameSystem.talkSystem.劇情進行中 == false && GameSystem.gameSystem.talkSystem.index != 0)
            {
                current進度++;

            }
        }
        else if (進度.增加進度條件.動畫結束)
        {
            if (進度.動畫執行.是否播放中 == false)
            {
                current進度++;
            }
        }
        else if (進度.增加進度條件.目標位置 != Vector3.zero)
        {
            if ((GameSystem.gameSystem.player.transform.position - 進度.增加進度條件.目標位置).magnitude < 15)
            {
                current進度++;
            }
        }
    }


    // IEnumerator 動畫執行(動畫執行 動畫執行)
    // {
    //     動畫data[] ani = 動畫執行.動畫data;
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

    //     動畫執行.是否播放中 = false;
    // }
}

