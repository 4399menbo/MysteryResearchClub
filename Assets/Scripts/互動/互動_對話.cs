using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 互動_對話 : Interactable
{
    // Start is called before the first frame update
    public 對話數據 對話數據;
    public override void 執行互動()
    {
        if (GameSystem.gameSystem.talkSystem.劇情進行中 == false)
        {
            GameSystem.gameSystem.PanelSystem.強制開啟對話(對話數據);
        }
    }
}
