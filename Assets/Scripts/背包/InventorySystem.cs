using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class InventorySystem : MonoBehaviour
{
    public List<InventorySlot> slots;

    [Header("UI組件")]

    [SerializeField] List<Text> 標籤 = new List<Text>();
    [SerializeField] List<文字翻譯> 標籤翻譯 = new List<文字翻譯>();
    List<GameObject> 道具欄prefabPool = new List<GameObject>();

    [SerializeField] RectTransform 道具列表;
    [SerializeField] GameObject 道具欄prefab;
    [SerializeField] RectTransform 資訊頁;
    [Header("特殊頁")]
    [SerializeField] Transform 特殊頁;
    [SerializeField] Image 特殊ICON;
    [SerializeField] Text 特殊名;
    [SerializeField] Text 特殊詳細內容;
    [SerializeField] Text 裝備按鈕文字;
    [SerializeField] 文字翻譯 裝備按鈕翻譯;
    [Header("道具頁")]
    [SerializeField] Transform 道具頁;
    [SerializeField] Image 道具ICON;
    [SerializeField] Text 道具名;
    [SerializeField] Text 道具詳細內容;
    [Header("合成頁")]
    [SerializeField] Transform 合成頁;
    [SerializeField] Image 合成ICON;
    [SerializeField] Text 合成名;
    [SerializeField] Text 合成詳細內容;
    [SerializeField] Text 需要道具;
    [SerializeField] 文字翻譯 需要道具前贅詞;
    [SerializeField] Text 合成按鈕文字;
    [SerializeField] 文字翻譯 合成按鈕翻譯;

    private void Start()
    {
        按鈕翻譯();
    }

    // private void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.O))
    //     {
    //         UpdateUI(0);
    //     }
    //     if (Input.GetKeyDown(KeyCode.I))
    //     {
    //         UpdateUI(1);
    //     }
    //     if (Input.GetKeyDown(KeyCode.U))
    //     {
    //         UpdateUI(2);
    //     }
    //     if (Input.GetKeyDown(KeyCode.Y))
    //     {
    //         UpdateUI(3);
    //     }
    // }
    public int 新增的道具對應標籤(ItemData item)
    {
        if (item.IsArms)
        {
            return 1;
        }
        else if (item.IsTool)
        {
            return 2;
        }
        else if (item.IsDocument)
        {
            return 3;
        }
        else
        {
            return 4;
        }
    }

    public void AddItem(ItemData item, int count = 1, bool isUpdate = true)
    {
        InventorySlot slot = FindItem(item.key);
        int 當前標籤 = 新增的道具對應標籤(item);
        if (slot != null)
        {
            // 文件
            if (item.IsDocument || item.IsArms || item.IsCraftItem)
                return;


            // 可堆疊
            if (item.IsTool)
            {
                if (item.Tool.stackable)
                {
                    slot.count = Mathf.Min(
                        slot.count + count,
                        item.Tool.maxStack);
                    if (isUpdate)
                        UpdateUI(當前標籤);
                    return;
                }
            }
        }

        // 新增一格
        slots.Add(new InventorySlot
        {
            item = item,
            count = count
        });
        if (isUpdate)
            UpdateUI(當前標籤);
    }

    public void RemoveItem(ItemData item, int count = 1, bool isUpdate = true)
    {
        InventorySlot slot = FindItem(item.key);
        int 當前標籤 = 新增的道具對應標籤(item);


        // 沒有這個物品
        if (slot == null)
            return;

        // 文件直接移除
        if (item.IsDocument || item.IsArms || item.IsCraftItem)
        {
            slots.Remove(slot);
            if (isUpdate)
                UpdateUI();
            return;
        }

        // 道具
        if (item.IsTool)
        {
            slot.count -= count;

            // 數量小於等於0就移除
            if (slot.count <= 0)
            {
                slots.Remove(slot);
            }
            if (isUpdate)
                UpdateUI();
        }
    }

    public InventorySlot FindItem(string key)
    {
        foreach (InventorySlot slot in slots)
        {
            if (!slot.IsEmpty && slot.item.key == key)
                return slot;
        }

        return null;
    }

    #region UI管理
    public void 按鈕翻譯()
    {
        language language = GameSystem.gameSystem.language;
        for (int i = 0; i < 標籤.Count; i++)
        {
            標籤[i].text = language.生成文字(標籤翻譯[i]);
        }

        裝備按鈕文字.text = language.生成文字(裝備按鈕翻譯);
        合成按鈕文字.text = language.生成文字(合成按鈕翻譯);
    }


    public void UpdateUI(int currentIndex = 1)
    {
        if (道具列表.childCount < slots.Count)
        {
            for (int i = 0; i < slots.Count - 道具列表.childCount; i++)
            {
                生成道具欄prefab();
            }
        }
        else if (道具列表.childCount > slots.Count)
        {
            for (int i = 0; i < 道具列表.childCount - slots.Count; i++)
            {
                銷毀道具欄prefab(道具列表.GetChild(i).gameObject);
            }
        }


        for (int i = 0; i < slots.Count; i++)
        {
            Transform 道具欄 = 道具列表.GetChild(i);
            道具欄.gameObject.SetActive(true);
            道具欄.Find("道具圖片背景/道具圖片").GetComponent<Image>().sprite = slots[i].item.icon;
            道具欄.Find("道具名稱").GetComponent<Text>().text = GameSystem.gameSystem.language.生成文字(slots[i].item.itemName);
            道具欄.Find("道具數量").GetComponent<Text>().text = slots[i].count.ToString();
            道具欄.GetComponent<openSlot>().itemData = slots[i].item;
        }

        if (currentIndex == 1)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (!slots[i].item.IsArms)
                {
                    道具列表.GetChild(i).gameObject.SetActive(false);
                }
            }
        }
        else if (currentIndex == 2)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (!slots[i].item.IsTool)
                {
                    道具列表.GetChild(i).gameObject.SetActive(false);
                }
            }
        }
        else if (currentIndex == 3)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (!slots[i].item.IsDocument)
                {
                    道具列表.GetChild(i).gameObject.SetActive(false);
                }
            }
        }
        else if (currentIndex == 4)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (!slots[i].item.IsCraftItem)
                {
                    道具列表.GetChild(i).gameObject.SetActive(false);
                }
            }
        }
    }

    public void 生成道具欄prefab()
    {
        if (道具欄prefabPool.Count > 0)
        {
            道具欄prefabPool[0].SetActive(true);
            道具欄prefabPool[0].transform.SetParent(道具列表);
            道具欄prefabPool.Remove(道具欄prefabPool[0]);
        }
        else
        {
            Instantiate(道具欄prefab, 道具列表, false);
        }
    }

    public void 銷毀道具欄prefab(GameObject gameObject)
    {
        gameObject.SetActive(false);
        gameObject.transform.SetParent(null);
        道具欄prefabPool.Add(gameObject);
    }

    public void 關閉資訊頁()
    {
        for (int i = 0; i < 資訊頁.childCount; i++)
        {
            資訊頁.GetChild(i).gameObject.SetActive(false);
        }
    }
    public void 特殊詳細頁(ItemData itemData)
    {
        特殊頁.localScale = new Vector3(0, 1, 1);
        //

        //動畫處理+關閉互動
        // 關閉UI互動
        // GameSystem.gameSystem.開關UI互動(GameSystem.gameSystem.PanelSystem.背包.GetChild(0), false);

        特殊頁.DOScale(1, 0.1f);
        // .OnComplete(() =>
        // {
        //     // 開UI互動
        //     GameSystem.gameSystem.開關UI互動(GameSystem.gameSystem.PanelSystem.背包.GetChild(0), true);
        // });

        特殊頁.gameObject.SetActive(true);
        特殊ICON.sprite = itemData.icon;
        language language = GameSystem.gameSystem.language;
        特殊名.text = language.生成文字(itemData.itemName);
        特殊詳細內容.text = language.生成文字(itemData.description);

    }
    public void 道具詳細頁(ItemData itemData)
    {
        道具頁.localScale = new Vector3(0, 1, 1);
        //

        //動畫處理+關閉互動
        // 關閉UI互動
        // GameSystem.gameSystem.開關UI互動(GameSystem.gameSystem.PanelSystem.背包.GetChild(0), false);

        道具頁.DOScale(1, 0.1f);
        // .OnComplete(() =>
        // {
        //     // 開UI互動
        //     GameSystem.gameSystem.開關UI互動(GameSystem.gameSystem.PanelSystem.背包.GetChild(0), true);
        // });

        道具頁.gameObject.SetActive(true);
        道具ICON.sprite = itemData.icon;
        道具名.text = GameSystem.gameSystem.language.生成文字(itemData.itemName);
        道具詳細內容.text = GameSystem.gameSystem.language.生成文字(itemData.description);
    }

    public void 合成詳細頁(CraftItem craftItem)
    {
        合成頁.localScale = new Vector3(0, 1, 1);
        // GameSystem.gameSystem.開關UI互動(GameSystem.gameSystem.PanelSystem.背包.GetChild(0), false);

        合成頁.DOScale(1, 0.1f);
        // .OnComplete(() =>
        // {
        //     // 開UI互動
        //     GameSystem.gameSystem.開關UI互動(GameSystem.gameSystem.PanelSystem.背包.GetChild(0), true);
        // });


        合成頁.gameObject.SetActive(true);
        合成ICON.sprite = craftItem.icon;
        language language = GameSystem.gameSystem.language;
        合成名.text = language.生成文字(craftItem.itemName);
        合成詳細內容.text = language.生成文字(craftItem.description);
        string 需要道具string = "";
        需要道具string += language.生成文字(需要道具前贅詞);
        for (int i = 0; i < craftItem.materials.Length; i++)
        {
            if (i != 0)
            {
                需要道具string += "+";
            }
            需要道具string += language.生成文字(craftItem.materials[i].item.itemName);
            需要道具string += ("*" + craftItem.materials[i].count);
        }
        需要道具.text = 需要道具string;

    }
    #endregion
}

[System.Serializable]
public class InventorySlot
{
    public ItemData item;
    public int count;

    public bool IsEmpty => item == null;
}