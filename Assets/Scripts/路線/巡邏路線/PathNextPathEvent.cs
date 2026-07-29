using UnityEngine;

[CreateAssetMenu(menuName = "路徑/路徑事件/下一條")]
public class PathNextPathEvent : PathEndEvent
{
    public int[] nextPaths;
    [SerializeField]
    private bool _是否可以返回當前路徑;

    public override bool 是否可以返回當前路徑()
    {
        return _是否可以返回當前路徑;
    }
    public override void ExecuteEvent(生物 target)
    {
        target.NextPath(nextPaths);
    }


}
