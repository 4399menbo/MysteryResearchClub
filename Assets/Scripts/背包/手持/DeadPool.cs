using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadPool : PoolObject
{
    [SerializeField] private float lifeTime = 3f;
    private float timer;


    private void OnEnable()
    {
        timer = 0f;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= lifeTime)
        {
            Return();
            return;
        }
    }

}
