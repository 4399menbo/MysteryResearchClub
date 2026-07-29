using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 互動_撿 : Interactable
{
    // Start is called before the first frame update
    [SerializeField] InventorySlot Slot;
    public override void 執行互動()
    {
        GameSystem.gameSystem.InventorySystem.AddItem(Slot.item, Slot.count);
        GameSystem.gameSystem.主UI.撿到道具UI更新(Slot);
        gameObject.SetActive(false);
    }
}
