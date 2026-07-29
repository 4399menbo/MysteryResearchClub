using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPool : PoolObject
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float power = 3;
    private float timer;
    Rigidbody rb;
    [SerializeField] float radius = 0.03f;

    [SerializeField] bool 彈力;


    private void OnEnable()
    {
        timer = 0f;
        rb = GetComponent<Rigidbody>();
    }



    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= lifeTime)
        {
            Return();
            return;
        }

        float distance = speed * Time.deltaTime;

        if (Physics.SphereCast(
            transform.position,
            radius,
            transform.forward,
            out RaycastHit hit,
            distance))
        {
            MonsterPool monster =
                hit.collider.GetComponentInParent<MonsterPool>();

            if (monster != null)
            {
                monster.受傷(power);
            }


            if (彈力)
            {
                // 算出反彈方向
                Vector3 reflectDirection =
                    Vector3.Reflect(transform.forward, hit.normal);

                // 移到碰撞點，並稍微離開表面
                transform.position =
                    hit.point + hit.normal * (radius + 0.001f);

                // 轉向反彈方向
                transform.rotation =
                    Quaternion.LookRotation(reflectDirection);
            }


            return;
        }

        transform.position +=
            transform.forward * distance;
    }


    // private void OnTriggerEnter(Collision collision)
    // {
    //     MonsterPool monster =
    //         collision.collider.GetComponent<MonsterPool>();

    //     if (monster != null)
    //     {
    //         monster.受傷(power);
    //     }

    //     // 取得碰撞面的法線
    //     Vector3 normal = collision.GetContact(0).normal;

    //     // 計算反射方向
    //     Vector3 direction = rb.velocity.normalized;
    //     Vector3 reflectDirection = Vector3.Reflect(direction, normal);

    //     // 改變子彈方向
    //     rb.velocity = reflectDirection * speed;

    //     // 讓模型也朝新的飛行方向
    //     if (reflectDirection.sqrMagnitude > 0.001f)
    //     {
    //         transform.rotation =
    //             Quaternion.LookRotation(reflectDirection);
    //     }
    // }
}
