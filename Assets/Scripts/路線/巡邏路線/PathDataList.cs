using UnityEngine;

[CreateAssetMenu(menuName = "路徑/生物路徑DataList")]
public class PathDataList : ScriptableObject
{
    [Header("路徑列表")]
    public PathData[] pathDatas;


    public PathPoint[] SetPath(int index)
    {
        if (index < 0 || index >= pathDatas.Length)
            return null;

        if (pathDatas[index] == null)
            return null;

        return pathDatas[index].CreatePath();
    }
}



[System.Serializable]
public class PathPoint
{
    public Vector3 position;
    public Vector3 normal;

    public float waitTime;

    public bool lookAtPlayer;

    public AnimationTrigger animationTrigger;
}