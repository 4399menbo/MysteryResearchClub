using UnityEngine;

[CreateAssetMenu(menuName = "路徑/線性路徑")]
public class 線性路徑 : PathData
{
    public override PathPoint[] CreatePath()
    {
        if (!TryGetPath(out Transform parent, out int count))
            return new PathPoint[0];

        PathPoint[] points = new PathPoint[count];

        AnimationTrigger lastTrigger = AnimationTrigger.None;

        for (int i = 0; i < count; i++)
        {
            points[i] = CreatePoint(parent.GetChild(i), ref lastTrigger);
        }

        return points;
    }
}