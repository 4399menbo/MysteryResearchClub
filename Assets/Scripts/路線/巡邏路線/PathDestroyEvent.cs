using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "路徑/路徑事件/消失")]
public class PathDestroyEvent : PathEndEvent
{
    public override bool 是否可以返回當前路徑()
    {
        return false;
    }
    public override void ExecuteEvent(生物 target)
    {
        target.DestroyPath();
    }
}

