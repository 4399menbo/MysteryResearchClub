
using UnityEngine;


public class openSlot : MonoBehaviour
{
    public ItemData itemData;
    // public CraftItem craftItem;

    public void open道具介紹()
    {
        GameSystem.gameSystem.InventorySystem.關閉資訊頁();
        if (itemData.IsArms)
        {
            GameSystem.gameSystem.手持系統.預覽武器 = itemData.Arms;
            GameSystem.gameSystem.InventorySystem.特殊詳細頁(itemData);
        }
        else if (itemData.IsTool)
        {
            GameSystem.gameSystem.InventorySystem.道具詳細頁(itemData);
        }
        else if (itemData.IsCraftItem)
        {
            GameSystem.gameSystem.craftSystem.craft = itemData.合成表;
            GameSystem.gameSystem.InventorySystem.合成詳細頁(itemData.合成表);
        }

    }

    // public void open合成介紹()
    // {
    //     GameSystem.gameSystem.craftSystem.合成詳細頁(craftItem);
    // }
}
