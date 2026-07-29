using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 互動_坐下 : Interactable
{
    public Transform pos;
    // Start is called before the first frame update
    public override void 執行互動()
    {
        GetComponent<Collider>().isTrigger = true;
        GameSystem.gameSystem.player.Sit(true, this);
    }

    public void 起立()
    {
        GetComponent<Collider>().isTrigger = false;
    }
}
