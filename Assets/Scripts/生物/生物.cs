using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// using Pathfinding;
public enum 生物狀態
{
    待機,
    巡邏,
    戰鬥
}

public abstract class 生物 : MonoBehaviour
{
    public string 生物名;
    // [SerializeField] PoolObject poolObject;
    [SerializeField] Animator ani;
    [Header("移動")]
    public float speed = 2f;

    [Header("狀態")]
    public 生物狀態 狀態 = 生物狀態.待機;

    [Header("巡邏路徑")]
    public PathDataList 路徑資料;

    protected int currentPathIndex = -1;
    protected PathData currentPathData;
    public PathPoint[] currentPath;
    protected int currentPointIndex;

    protected float waitTimer;
    protected bool isMoving = false;
    //紀錄起點path到終點path可以回到上一條的bool值
    Stack<PathHistory> pathHistory;
    protected bool 路線翻轉 = false;

    [Header("戰鬥路徑")]
    public AnimationTrigger 追蹤動畫;
    // [SerializeField] bool 是否旋轉;
    [SerializeField] protected float repathRate = 0.2f;
    public float loseDistance = 10;
    [SerializeField] public float attackDistance = 0.3f;
    public Path_Finder pathFinder;

    public Transform attackTarget;
    public List<Node> nodes;
    public List<Vector3> paths;
    // private Path path;
    public int currentWaypoint;
    private float repathTimer;
    public bool isAttacking;
    public float currentSecond = 0;
    [SerializeField] float AttackSecond = 1;
    public int maxClimbHeight;


    private void Awake()
    {
        pathHistory = new Stack<PathHistory>();
        paths = new List<Vector3>();
        nodes = new List<Node>();
        pathFinder = new Path_Finder();
    }

    private void OnEnable()
    {
        GameSystem.gameSystem.生物總管.Register(this);
        狀態 = 生物狀態.待機;
        currentSecond = AttackSecond;
    }

    private void OnDisable()
    {
        GameSystem.gameSystem.生物總管.Unregister(this);

    }



    public void Run()
    {
        RunVoid();
        switch (狀態)
        {
            case 生物狀態.待機:
                OnIdle();
                break;

            case 生物狀態.巡邏:
                OnMove();
                break;

            case 生物狀態.戰鬥:
                OnAttack();
                break;
        }
    }

    public virtual void RunVoid()
    {

    }


    #region 狀態

    protected virtual void OnIdle()
    {

    }

    protected virtual void OnMove()
    {
        MovePath();
    }

    protected virtual void OnAttack()
    {
        AttackMove();
    }

    #endregion

    public void 更換動畫(AnimationTrigger animationTrigger)
    {
        更換動畫執行(animationTrigger);
        ani.SetTrigger(animationTrigger.ToString());
    }
    public virtual void 更換動畫執行(AnimationTrigger animationTrigger)
    {

    }

    public void 隱藏自己()
    {
        if (TryGetComponent<PoolObject>(out PoolObject poolObject))
        {
            poolObject.Return();
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    #region 待機模式
    public virtual void StartIdle()
    {
        更換動畫(AnimationTrigger.Idle);
        狀態 = 生物狀態.待機;
    }
    #endregion

    #region 巡邏模式

    //路徑初始化
    public virtual void SetPath(int index)
    {
        if (!LoadPath(index))
            return;

        pathHistory.Clear();
        isMoving = false;
        路線翻轉 = false;

        StartMove();
    }

    //加載串接路徑
    protected virtual bool LoadPath(int index, bool reverse = false)
    {
        if (路徑資料 == null)
            return false;

        PathPoint[] path = 路徑資料.SetPath(index);

        if (reverse)
        {
            System.Array.Reverse(path);
            FixAnimationTrigger(path);
        }

        if (path == null || path.Length == 0)
            return false;

        currentPathIndex = index;
        currentPathData = 路徑資料.pathDatas[index];
        currentPath = path;
        currentPointIndex = 0;
        waitTimer = 0;
        更換動畫(currentPath[0].animationTrigger);
        // 

        return true;
    }

    protected virtual void StartMove()
    {
        狀態 = 生物狀態.巡邏;
    }

    protected virtual void MovePath()
    {
        if (currentPath == null)
            return;

        if (currentPointIndex >= currentPath.Length)
        {
            FinishPath();
            return;
        }

        if (waitTimer > 0)
        {
            waitTimer -= Time.deltaTime;
            return;
        }


        PathPoint point = currentPath[currentPointIndex];

        Vector3 dir = point.position - transform.position;




        if (dir.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(dir, point.normal);

            MoveTo(dir.normalized);
        }
        if (!isMoving)
        {
            // Debug.Log($"Play Walk  Point={currentPointIndex}");

            isMoving = true;

            if (point.animationTrigger != AnimationTrigger.None)
            {
                更換動畫(point.animationTrigger);
                // ani.SetTrigger(point.animationTrigger.ToString());
                // isFly = (currentPath[0].animationTrigger == AnimationTrigger.Fly);
            }

        }
        else if (Vector3.Distance(transform.position, point.position) < 0.1f)
        {
            ReachPoint(point);
        }




    }

    protected virtual void ReachPoint(PathPoint point)
    {
        // Debug.Log(currentPointIndex + "Idle");

        waitTimer = point.waitTime;

        if (currentPointIndex == 0 &&
    currentPath.Length > 1)
        {
            Vector3 dir = currentPath[1].position - point.position;

            if (dir.sqrMagnitude > 0.001f)
            {
                transform.rotation =
                    Quaternion.LookRotation(dir.normalized, point.normal);
            }
        }


        if (waitTimer > 0)
        {
            isMoving = false;
            更換動畫(AnimationTrigger.Idle);
        }

        currentPointIndex++;
    }

    protected virtual void FinishPath()
    {

        if (currentPathData != null &&
            currentPathData.pathEndEvent != null)
        {
            if (!路線翻轉)
            {
                //正常的END判定
                ExecutePathEvent();
            }
            else
            {
                //如果翻轉不觸發END改返回上一條
                ReturnPreviousPath();

            }
        }
    }

    protected virtual void ExecutePathEvent()
    {
        pathHistory.Push(new PathHistory
        {
            pathIndex = currentPathIndex,
            returnPrevious = currentPathData.pathEndEvent.是否可以返回當前路徑()
        });


        currentPathData.pathEndEvent.Execute(this);
    }
    protected virtual void ReturnPreviousPath()
    {
        if (pathHistory.Count == 0)
        {
            print("0");
            FinishReturn();
            return;
        }

        PathHistory history = pathHistory.Pop();

        if (!history.returnPrevious)
        {
            print("1");
            FinishReturn();
            return;
        }

        LoadPath(history.pathIndex, true);
    }

    protected virtual void FinishReturn()
    {
        路線翻轉 = false;
        ReverseCurrentPath();
        pathHistory.Clear();
    }

    protected virtual void ReverseCurrentPath()
    {
        if (currentPath == null)
            return;
        LoadPath(currentPathIndex, true);
    }

    protected void FixAnimationTrigger(PathPoint[] path)
    {
        for (int i = path.Length - 1; i > 0; i--)
        {
            if (path[i].animationTrigger == AnimationTrigger.None)
                continue;

            int j = i - 1;

            // 一直往前找 None
            while (j >= 0 &&
                   path[j].animationTrigger == AnimationTrigger.None)
            {
                // 交換 Trigger
                AnimationTrigger temp = path[j].animationTrigger;
                path[j].animationTrigger = path[j + 1].animationTrigger;
                path[j + 1].animationTrigger = temp;

                j--;
            }
        }
    }

    #endregion

    #region 巡邏模式EndEvent

    public virtual void LoopPath()
    {
        路線翻轉 = true;
        ReverseCurrentPath();
        StartMove();
    }

    public virtual void NextPath(int[] nextPaths)
    {
        if (nextPaths == null || nextPaths.Length == 0)
        {
            Debug.LogWarning($"{name} 沒有設定下一條路徑");
            return;
        }

        int index = nextPaths[Random.Range(0, nextPaths.Length)];

        if (index < 0 || index >= 路徑資料.pathDatas.Length)
        {
            Debug.LogError($"{name} 的下一條路徑索引超出範圍");
            return;
        }

        LoadPath(index);
    }

    public virtual void StopPath()
    {
        狀態 = 生物狀態.待機;
        pathHistory.Clear();
    }

    public virtual void DestroyPath()
    {
        // gameObject.SetActive(false);
        pathHistory.Clear();
        隱藏自己();
        // Return();
    }

    #endregion

    #region 攻擊模式
    public virtual void StartAttack(Transform target)
    {
        if (target == null)
            return;

        attackTarget = target;

        // seeker.StartPath(transform.position, attackTarget.position, OnPathComplete);
        GridGenerator gridGenerator = GameSystem.gameSystem.路線網格;
        Node startNode = gridGenerator.FindNearestNode(transform);
        Node goalNode = gridGenerator.FindNearestNode(attackTarget);
        OnPathComplete(startNode, goalNode);

        repathTimer = 0f;
        isAttacking = false;
        狀態 = 生物狀態.戰鬥;
        更換動畫(追蹤動畫);
    }

    public virtual void OnPathComplete(Node startNode, Node goalNode)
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

        for (int i = 0; i < nodePath.Count; i++)
        {
            Vector3 pos = nodePath[i].position;
            paths.Add(pos);
        }
        paths.Add(attackTarget.position);
    }
    public virtual void AttackMove()
    {
        if (attackTarget == null)
        {
            StopAttack();
            return;
        }

        if (isAttacking)
            return;

        if (currentSecond < AttackSecond)
        {
            currentSecond += Time.deltaTime;
        }

        float distance = Vector3.Distance(transform.position, attackTarget.position);
        float spacing = GameSystem.gameSystem.路線網格.spacing;

        if (distance >= loseDistance)
        {
            StopAttack();
            return;
        }
        else if (distance <= attackDistance && currentSecond >= AttackSecond)
        {

            StartAttackAnimation();
        }
        else if (distance < spacing * 3)
        {
            Vector3 dir = attackTarget.position - transform.position;

            // if (!是否旋轉)
            // {
            //     dir.y = 0;
            // }

            if (dir.sqrMagnitude > 0.0001f)
            {
                MoveTo(dir.normalized);
                dir.y = 0;
                transform.rotation =
                    Quaternion.LookRotation(dir.normalized, Vector3.up);
            }
        }
        else
        {
            repathTimer += Time.deltaTime;

            if (repathTimer >= repathRate)
            {
                repathTimer = 0f;
                GridGenerator gridGenerator = GameSystem.gameSystem.路線網格;
                Node startNode;
                if (nodes != null && nodes.Count > currentWaypoint)
                {
                    startNode = nodes[currentWaypoint];
                }
                else
                {
                    startNode = gridGenerator.FindNearestNode(transform);
                }

                Node goalNode = gridGenerator.FindNearestNode(attackTarget);
                OnPathComplete(startNode, goalNode);
            }

            if (paths != null && currentWaypoint < paths.Count)
            {
                Vector3 target = paths[currentWaypoint];
                Vector3 dir = target - transform.position;
                // if (!是否旋轉)
                // {
                //     dir.y = 0;
                // }

                if (dir.sqrMagnitude > 0.0001f)
                {
                    MoveTo(dir.normalized);
                    dir.y = 0;
                    transform.rotation =
                        Quaternion.LookRotation(dir.normalized, Vector3.up);
                }

                if (Vector3.Distance(transform.position, target) < spacing)
                {
                    currentWaypoint++;
                }

            }
        }
    }

    protected virtual void StartAttackAnimation()
    {
        if (isAttacking)
            return;

        isAttacking = true;
        更換動畫(AnimationTrigger.Attack);
        // animator.SetTrigger("Attack");
    }

    public virtual void Attack() { }

    public virtual void StopAttack()
    {
        isAttacking = false;

        attackTarget = null;

        paths = null;

        currentWaypoint = 0;

        狀態 = 生物狀態.巡邏;
    }
    #endregion

    public virtual void MoveTo(Vector3 dir)
    {
        transform.position += dir * speed * Time.deltaTime * 移速倍率();
    }

    public virtual float 移速倍率()
    {
        return 1;
    }
}