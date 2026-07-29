using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterPool : PoolObject
{
    [SerializeField] float maxhp = 10;
    private float hp;
    [SerializeField] int 死亡生成;


    private void OnEnable()
    {
        hp = maxhp;
    }

    public void 受傷(float power)
    {
        if (hp - power < 0)
        {
            print("die");
            生成屍體();
            Return();
        }
        else
        {
            hp -= power;
        }
    }


    public void 生成屍體()
    {
        GameSystem.gameSystem.poolSystem.GetObject(死亡生成, transform.position, transform.rotation);
    }
}
