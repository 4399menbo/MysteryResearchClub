using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CraftSystem : MonoBehaviour
{
    public CraftItem craft;
    // public InventorySystem inventory;
    // List<GameObject> 合成欄prefabPool = new List<GameObject>();
    // [SerializeField] GameObject 合成欄prefab;
    // [SerializeField] Transform 合成列表;
    // [SerializeField] RectTransform 資訊頁;

    // public void UpdateUI(CraftItem[] craft)
    // {
    //     if (合成列表.childCount < craft.Length)
    //     {
    //         for (int i = 0; i < craft.Length - 合成列表.childCount; i++)
    //         {
    //             生成合成欄prefab();
    //         }
    //     }
    //     else if (合成列表.childCount > craft.Length)
    //     {
    //         for (int i = 0; i < 合成列表.childCount - craft.Length; i++)
    //         {
    //             銷毀合成欄prefab(合成列表.GetChild(i).gameObject);
    //         }
    //     }


    //     for (int i = 0; i < craft.Length; i++)
    //     {
    //         Transform 合成欄 = 合成列表.GetChild(i);
    //         合成欄.gameObject.SetActive(true);
    //         合成欄.Find("道具圖片背景/道具圖片").GetComponent<Image>().sprite = craft[i].result.item.icon;
    //         合成欄.Find("道具名稱").GetComponent<Text>().text = GameSystem.gameSystem.language.生成文字(craft[i].result.item.itemName);
    //         合成欄.Find("道具數量").GetComponent<Text>().text = craft[i].result.count.ToString();
    //         // 合成欄.GetComponent<openSlot>().craftItem = craft[i];
    //     }
    // }



    public void Make()
    {
        InventorySystem inventory = GameSystem.gameSystem.InventorySystem;
        // 檢查材料
        foreach (ItemAmount material in craft.materials)
        {
            InventorySlot slot = inventory.FindItem(material.item.key);

            if (slot == null || slot.count < material.count)
            {
                Debug.Log("材料不足");
                return;
            }
        }

        // 扣材料
        foreach (ItemAmount material in craft.materials)
        {
            inventory.RemoveItem(material.item, material.count, false);
        }

        // 給合成物
        inventory.AddItem(craft.result.item, craft.result.count, true);

        // UpdateUI();
    }

    // public void 生成合成欄prefab()
    // {
    //     if (合成欄prefabPool.Count > 0)
    //     {
    //         合成欄prefabPool[0].SetActive(true);
    //         合成欄prefabPool[0].transform.SetParent(合成列表);
    //         合成欄prefabPool.Remove(合成欄prefabPool[0]);
    //     }
    //     else
    //     {
    //         Instantiate(合成欄prefab, 合成列表, false);
    //     }
    // }

    // public void 銷毀合成欄prefab(GameObject gameObject)
    // {
    //     gameObject.SetActive(false);
    //     gameObject.transform.SetParent(null);
    //     合成欄prefabPool.Add(gameObject);
    // }

    // public void 關閉資訊頁()
    // {
    //     for (int i = 0; i < 資訊頁.childCount; i++)
    //     {
    //         資訊頁.GetChild(i).gameObject.SetActive(false);
    //     }
    // }
}