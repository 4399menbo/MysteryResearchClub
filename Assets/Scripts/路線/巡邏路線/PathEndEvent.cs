using UnityEngine;

public abstract class PathEndEvent : ScriptableObject
{
    public abstract bool 是否可以返回當前路徑();
    public bool 是否加進度;

    public void Execute(生物 target)
    {
        if (是否加進度)
        {
            遊戲進度.current進度 += 1;
        }
        ExecuteEvent(target);
    }

    public abstract void ExecuteEvent(生物 target);

}

[System.Serializable]
public class PathHistory
{
    public int pathIndex;
    public bool returnPrevious;
}