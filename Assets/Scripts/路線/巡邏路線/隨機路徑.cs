using UnityEngine;

[CreateAssetMenu(menuName = "路徑/隨機路徑")]
public class 隨機路徑 : PathData
{
    public override PathPoint[] CreatePath()
    {
        if (!TryGetPath(out Transform parent, out int count))
            return new PathPoint[0];

        PathPoint[] points = new PathPoint[count];

        int lastIndex = -1;
        AnimationTrigger lastTrigger = AnimationTrigger.None;

        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, parent.childCount);

            while (parent.childCount > 1 && index == lastIndex)
            {
                index = Random.Range(0, parent.childCount);
            }

            lastIndex = index;

            points[i] = CreatePoint(parent.GetChild(index), ref lastTrigger);

        }

        return points;
    }
}