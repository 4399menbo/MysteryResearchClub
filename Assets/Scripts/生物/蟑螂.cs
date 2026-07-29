using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 蟑螂 : 生物
{
    public float flyspeed = 2f;
    public bool isFly;
    private Transform 原始parent;
    private bool is停留中 = false;
    [SerializeField] float 停留時間 = 3;
    private float 當前停留時間 = 0;
    private int[] 飛回地點 ={
        1,6,7
    };

    // [SerializeField] Transform 攻擊抵達位置;

    public override void RunVoid()
    {
        if (狀態 == 生物狀態.待機 && is停留中 == true)
        {
            當前停留時間 += Time.deltaTime;
            if (當前停留時間 > 停留時間)
            {
                transform.SetParent(原始parent);
                // transform.localPosition = Vector3.zero;
                // transform.localRotation = Quaternion.identity;
                當前停留時間 = 0;
                is停留中 = false;
                SetPath(
                    飛回地點[Random.Range(0, 飛回地點.Length)]
                );
            }
        }
    }


    public override void 更換動畫執行(AnimationTrigger animationTrigger)
    {
        isFly = (animationTrigger == AnimationTrigger.Fly);
    }

    public override void OnPathComplete(Node startNode, Node goalNode)
    {
        GridGenerator gridGenerator = GameSystem.gameSystem.路線網格;
        if (startNode == null || goalNode == null)
            return;

        List<Node> nodePath = pathFinder.FindPath(
            gridGenerator.nodes,
            startNode,
            goalNode,
            maxClimbHeight);

        if (nodePath == null)
            return;

        currentWaypoint = 0;
        nodes = nodePath;
        paths.Clear();
        paths.Capacity = Mathf.Max(paths.Capacity, nodePath.Count);

        Vector2 a = new Vector2(transform.position.x, transform.position.z);
        Vector2 b = new Vector2(attackTarget.position.x, attackTarget.position.z);
        Vector2 ab = b - a;

        for (int i = 0; i < nodePath.Count; i++)
        {
            Vector3 pos = nodePath[i].position;

            float y = pos.y;

            if (ab.sqrMagnitude > 0.0001f)
            {
                Vector2 c = new Vector2(pos.x, pos.z);
                Vector2 ac = c - a;

                float t = Mathf.Clamp01(Vector2.Dot(ac, ab) / ab.sqrMagnitude);

                y = Mathf.Lerp(
                    transform.position.y,
                    attackTarget.position.y,
                    t);
            }

            paths.Add(new Vector3(pos.x, y, pos.z));
        }

        paths.Add(attackTarget.position);
    }


    public override void Attack()
    {
        // Transform camera = attackTarget;
        原始parent = transform.parent;
        transform.SetParent(attackTarget);

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        is停留中 = true;
        StartIdle();
    }

    public override float 移速倍率()
    {
        return (isFly ? flyspeed : 1);
    }
}
