using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 手持系統 : MonoBehaviour
{
    public 特殊武器 預覽武器;
    特殊武器 current武器;
    float current秒數;
    [SerializeField] Transform 手;

    public void Run()
    {
        if (current武器 != null)
        {
            if (current武器.冷卻秒數 >= current秒數)
                current秒數 += Time.deltaTime;
            if (Input.GetKey(KeyCode.Mouse0))
            {
                Use();
            }
        }
    }

    public void switch道具()
    {
        current武器 = 預覽武器;
        current秒數 = current武器.冷卻秒數;
        for (int i = 0; i < 手.childCount; i++)
        {
            Destroy(手.GetChild(i).gameObject);
        }
        Instantiate(預覽武器.手持prefab, Vector3.zero, Quaternion.identity, 手);
    }

    public void Use()
    {
        if (current武器.冷卻秒數 < current秒數)
        {
            current秒數 = 0;
            手.GetChild(0).GetComponent<Animator>().SetTrigger("USE");
        }
    }
}
