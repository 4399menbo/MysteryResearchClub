using System.Collections.Generic;
using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    public Vector3 origin;
    [SerializeField] int maxClimbCells = 4;
    public int width = 100;
    public int length = 100;
    public int height = 10;

    public float spacing = 0.5f;

    public Dictionary<Vector3Int, Node> nodes;
    // public Transform start;
    // public Transform goal;
    // public List<Node> currentPath;

    // [SerializeField] int maxLenth;
    // Path_Finder pathFinder;

    void Start()
    {
        // pathFinder = new Path_Finder();
        Generate();
    }

    // private void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.L))
    //     {
    //         TestPath();
    //     }
    // }

    // public void TestPath()
    // {
    //     Node startNode = FindNearestNode(start);
    //     Node goalNode = FindNearestNode(goal);

    //     if (startNode == null)
    //     {
    //         Debug.Log("找不到起點");
    //         return;
    //     }

    //     if (goalNode == null)
    //     {
    //         Debug.Log("找不到終點");
    //         return;
    //     }

    //     currentPath = pathFinder.FindPath(nodes, startNode, goalNode, maxLenth);

    //     if (currentPath == null)
    //     {
    //         Debug.Log("沒有路徑");
    //         return;
    //     }

    //     Debug.Log("找到路徑，共 " + currentPath.Count + " 個節點");
    // }
    // [ContextMenu("Generate")]

    public void Generate()
    {
        nodes = new Dictionary<Vector3Int, Node>();
        nodes.Clear();

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < length; z++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector3 samplePos =
                        origin +
                        new Vector3(
                            x * spacing,
                            y * spacing,
                            z * spacing);

                    // if (Physics.Raycast(samplePos, Vector3.left, spacing))
                    //     continue;
                    // if (Physics.Raycast(samplePos, Vector3.right, spacing))
                    //     continue;
                    // if (Physics.Raycast(samplePos, Vector3.forward, spacing))
                    //     continue;
                    // if (Physics.Raycast(samplePos, Vector3.back, spacing))
                    //     continue;

                    if (!Physics.Raycast(samplePos, Vector3.down, out RaycastHit hit, spacing))
                        continue;

                    Vector3Int index = new Vector3Int(
                        Mathf.RoundToInt((samplePos.x - origin.x) / spacing),
                        Mathf.RoundToInt((samplePos.y - origin.y) / spacing),
                        Mathf.RoundToInt((samplePos.z - origin.z) / spacing)
                    );

                    //  移除下面重複節點
                    int removeY = y - 1;

                    while (true)
                    {
                        Vector3Int lower = new Vector3Int(x, removeY, z);

                        if (!nodes.Remove(lower))
                            break;

                        removeY--;
                    }

                    nodes[index] = new Node(index, hit.point);
                    nodes[index].height = index.y;
                }
            }
        }

        Vector3Int[] dirs =
        {
            Vector3Int.left,
            Vector3Int.right,
            Vector3Int.forward,
            Vector3Int.back
        };

        foreach (Node node in nodes.Values)
        {
            // 左右前後
            foreach (Vector3Int dir in dirs)
            {
                for (int i = 0; i < maxClimbCells; i++)
                {
                    if (!nodes.TryGetValue(node.index + dir + Vector3Int.up * i, out Node neighbor))
                        continue;

                    // if (i == 0)
                    // {
                    Vector3 start = node.position;
                    Vector3 end = neighbor.position + Vector3.up * 0.2f;
                    start = new Vector3(start.x, end.y, start.z);

                    if (Physics.Linecast(start, end))
                        continue;
                    // }


                    node.neighbors.Add(neighbor);
                }

                for (int i = 1; i < maxClimbCells; i++)
                {
                    if (!nodes.TryGetValue(node.index + dir + Vector3Int.down * i, out Node neighbor))
                        continue;

                    Vector3 start = node.position;
                    Vector3 end = neighbor.position + Vector3.up * 0.2f;
                    end = new Vector3(end.x, start.y, end.z);

                    if (Physics.Linecast(start, end))
                        continue;


                    node.neighbors.Add(neighbor);
                }

            }

            // // 往上找最近的平台
            // for (int i = 1; i <= maxClimbCells; i++)
            // {
            //     if (!nodes.TryGetValue(node.index + Vector3Int.up * i, out Node neighbor))
            //         continue;
            //     node.neighbors.Add(neighbor);
            //     break;
            // }

            // // 往下找最近的平台
            // for (int i = 1; i <= maxClimbCells; i++)
            // {
            //     if (!nodes.TryGetValue(node.index + Vector3Int.down * i, out Node neighbor))
            //         continue;

            //     node.neighbors.Add(neighbor);
            //     break;
            // }
        }

        Debug.Log($"Generate Finish : {nodes.Count} Nodes");
    }

    // public bool TryGetNode(Vector3Int index, out Node node)
    // {
    //     return nodes.TryGetValue(index, out node);
    // }

    // public bool TryGetNode(Vector3 worldPosition, out Node node)
    // {
    //     Vector3Int index = WorldToIndex(worldPosition);
    //     return nodes.TryGetValue(index, out node);
    // }

    public Node FindNearestNode(Transform target, int maxRadius = 20)
    {
        Vector3 origin = target.position + target.up;
        Vector3Int center = WorldToIndex(origin);

        if (nodes.TryGetValue(center, out Node node))
            return node;

        for (int y = 0; y >= -maxRadius; y--)
        {
            Vector3Int index = center + new Vector3Int(0, y, 0);

            if (nodes.TryGetValue(index, out node))
                return node;
        }
        return null;
    }

    private Vector3Int WorldToIndex(Vector3 worldPos)
    {
        return new Vector3Int(
            Mathf.RoundToInt((worldPos.x - origin.x) / spacing),
            Mathf.RoundToInt((worldPos.y - origin.y) / spacing),
            Mathf.RoundToInt((worldPos.z - origin.z) / spacing)
        );
    }

    // void OnDrawGizmosSelected()
    // {
    //     if (nodes == null)
    //         return;

    //     // 所有節點
    //     Gizmos.color = Color.green;

    //     foreach (Node node in nodes.Values)
    //     {
    //         Gizmos.DrawSphere(node.position, spacing * 0.15f);
    //     }

    //     // 路徑
    //     if (currentPath == null || currentPath.Count < 2)
    //         return;

    //     Gizmos.color = Color.red;

    //     for (int i = 0; i < currentPath.Count - 1; i++)
    //     {
    //         Gizmos.DrawLine(
    //             currentPath[i].position,
    //             currentPath[i + 1].position);
    //     }
    // }
}