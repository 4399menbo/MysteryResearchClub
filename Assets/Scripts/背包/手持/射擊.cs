using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 射擊 : MonoBehaviour
{
    [SerializeField] int 子彈索引;
    [SerializeField] Transform pos;
    public void 發射子彈()
    {
        GameSystem.gameSystem.poolSystem.GetObject(子彈索引, pos.position, pos.rotation);
    }
}
