using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PanelSystem : MonoBehaviour
{
    public bool isLock = true;

    public Transform 背包;
    public Transform 對話;

    bool 檢查panel()
    {
        if (對話.gameObject.activeSelf
        || 背包.gameObject.activeSelf)
        {
            return true;
        }
        else
        {
            return false;
        }
    }


    public bool 開關panel(Transform panel)
    {
        // panel.gameObject.SetActive(!panel.gameObject.activeSelf);
        if (!檢查panel())
        {
            isLock = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            panel.gameObject.SetActive(true);
            return true;
        }
        else if (panel.gameObject.activeSelf)
        {
            isLock = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            panel.gameObject.SetActive(false);
            return false;
        }
        else
        {
            return false;
        }
    }

    public void 強制關閉對話()
    {
        開關panel(對話);
    }

    public void 強制開啟對話(對話數據 對話數據)
    {
        // if (炮台商店panel.gameObject.activeSelf)
        // {
        //     關閉炮台商店UI();
        // }
        // else if (背包panel.gameObject.activeSelf)
        // {
        //     關閉背包UI();
        // }
        // else if (聊天管理.panel.gameObject.activeSelf)
        // {
        //     開啟手機UI();
        // }
        if (背包.gameObject.activeSelf)
        {
            關閉背包UI();
        }


        if (開關panel(對話))
        {
            GameSystem.gameSystem.talkSystem.set對話(對話數據);
        }
    }

    void 關閉背包UI()
    {
        背包.gameObject.SetActive(false);
    }

    public void 開關背包(Transform panel)
    {
        if (開關panel(panel))
        {
            GameSystem.gameSystem.InventorySystem.關閉資訊頁();
            Transform book = panel.GetChild(0);
            book.localScale = new Vector3(0, 1, 1);
            //

            //動畫處理+關閉互動
            // 關閉UI互動
            // GameSystem.gameSystem.開關UI互動(book, false);

            book.DOScale(1, 0.1f);
            // .OnComplete(() =>
            // {
            //     // 開UI互動
            //     GameSystem.gameSystem.開關UI互動(book, true);
            // });
        }

    }

}
