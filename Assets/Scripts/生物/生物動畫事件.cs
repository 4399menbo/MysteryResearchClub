using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 生物動畫事件 : MonoBehaviour
{
    private 生物 生物;
    // Start is called before the first frame update
    private void Awake()
    {
        生物 = transform.parent.GetComponent<生物>();
    }
    public virtual void AttackFinish()
    {
        生物.isAttacking = false;
        生物.currentSecond = 0;


        if (生物.attackTarget == null)
        {
            生物.StopAttack();
            return;
        }

        float distance = Vector3.Distance(生物.transform.position, 生物.attackTarget.position);

        if (distance >= 生物.loseDistance)
        {
            生物.StopAttack();
        }
        else if (distance < 生物.attackDistance)
        {
            生物.Attack();
        }
        else
        {
            生物.更換動畫(生物.追蹤動畫);
        }
    }

}
