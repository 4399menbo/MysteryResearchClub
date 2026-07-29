using UnityEngine;

public abstract class PathData : ScriptableObject
{
    // public string pathName;

    public GameObject pathPrefab;

    public PathEndEvent pathEndEvent;

    [Tooltip("(-2 = 隨機長度)(-1 = 使用全部子物件)(1~N = 固定長度)")]
    public int stepCount = -1;

    public abstract PathPoint[] CreatePath();

    protected bool TryGetPath(out Transform parent, out int count)
    {
        parent = null;
        count = 0;

        if (pathPrefab == null)
        {
            Debug.LogError($"{name} 沒有指定 PathPrefab");
            return false;
        }

        parent = pathPrefab.transform;

        if (parent.childCount == 0)
        {
            Debug.LogError($"{name} 的 PathPrefab 沒有任何子物件");
            return false;
        }

        switch (stepCount)
        {
            case -2:
                // 隨機 1 ~ 子物件數量
                count = Random.Range(1, parent.childCount + 1);
                break;

            case -1:
                // 全部
                count = parent.childCount;
                break;

            default:
                count = stepCount;
                break;
        }

        if (count > parent.childCount)
        {
            Debug.LogError($"{name} 的 StepCount({count}) 超過 PathPrefab 子物件數量({parent.childCount})");
            return false;
        }

        if (count <= 0)
        {
            Debug.LogError($"{name} 的 StepCount 必須大於 0");
            return false;
        }

        return true;
    }

    protected PathPoint CreatePoint(Transform point, ref AnimationTrigger lastTrigger)
    {
        PathNode node = point.GetComponent<PathNode>();

        AnimationTrigger trigger = AnimationTrigger.None;
        float waitTime = node != null ? node.GetWaitTime() : 0f;

        if (node != null)
        {
            trigger = node.animationTrigger;

            if (waitTime == 0 && trigger == lastTrigger)
            {
                trigger = AnimationTrigger.None;
            }

            lastTrigger = node.animationTrigger;
        }
        // Debug.Log(trigger.ToString());
        return new PathPoint
        {
            position = point.position,
            normal = point.up,
            waitTime = waitTime,
            lookAtPlayer = node != null && node.lookAtPlayer,
            animationTrigger = trigger
        };
    }
}
