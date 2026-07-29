using UnityEngine;

public class PathNode : MonoBehaviour
{
    public bool lookAtPlayer;

    public AnimationTrigger animationTrigger;

    [Header("等待時間設定")]
    public WaitMode waitMode;

    public float waitTime = 0f;

    public Vector2 randomWaitTime;

    public float GetWaitTime()
    {
        switch (waitMode)
        {
            case WaitMode.None:
                return 0;

            case WaitMode.Fixed:
                return waitTime;

            case WaitMode.Random:
                return Random.Range(randomWaitTime.x, randomWaitTime.y);
        }

        return 0;
    }
}

public enum WaitMode
{
    None,
    Fixed,
    Random
}

public enum AnimationTrigger
{
    Walk,
    Idle,
    Fly,
    None,
    Attack
}