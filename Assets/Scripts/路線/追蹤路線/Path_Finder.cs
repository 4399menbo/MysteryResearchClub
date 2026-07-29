using System.Collections.Generic;
using UnityEngine;

public class Path_Finder
{
    private readonly Dictionary<Node, PathRecord> records = new Dictionary<Node, PathRecord>();
    private readonly List<Node> open = new List<Node>();
    private readonly HashSet<Node> openSet = new HashSet<Node>();

    private readonly HashSet<Node> closed = new HashSet<Node>();
    private readonly List<Node> path = new List<Node>();


    public List<Node> FindPath(
    Dictionary<Vector3Int, Node> nodes,
    Node start,
    Node goal,
    int maxClimbHeight)
    {
        records.Clear();
        open.Clear();
        openSet.Clear();
        closed.Clear();
        path.Clear();

        PathRecord startRecord = GetRecord(start);
        startRecord.g = 0;
        startRecord.h = Vector3.Distance(start.position, goal.position);
        startRecord.parent = null;

        open.Add(start);
        openSet.Add(start);

        while (open.Count > 0)
        {
            int bestIndex = 0;
            PathRecord bestRecord = GetRecord(open[0]);

            for (int i = 1; i < open.Count; i++)
            {
                PathRecord record = GetRecord(open[i]);

                if (record.f < bestRecord.f)
                {
                    bestIndex = i;
                    bestRecord = record;
                }
            }

            Node current = open[bestIndex];

            open.RemoveAt(bestIndex);
            openSet.Remove(current);

            if (current == goal)
                return Retrace(goal);

            closed.Add(current);

            PathRecord currentRecord = GetRecord(current);

            foreach (Node neighbor in current.neighbors)
            {
                if (closed.Contains(neighbor))
                    continue;

                float climbHeight = Mathf.Abs(neighbor.height - current.height);

                float climbCost = 0f;

                if (climbHeight > maxClimbHeight)
                {
                    climbCost = 100f * climbHeight;
                }

                Vector3 offset = neighbor.position - current.position;
                offset.y = 0;

                float newCost =
                    currentRecord.g +
                    offset.magnitude +
                    climbCost;

                PathRecord neighborRecord = GetRecord(neighbor);

                if (!openSet.Contains(neighbor) || newCost < neighborRecord.g)
                {
                    neighborRecord.g = newCost;
                    neighborRecord.h = Vector3.Distance(
                        neighbor.position,
                        goal.position);

                    neighborRecord.parent = current;

                    if (openSet.Add(neighbor))
                    {
                        open.Add(neighbor);
                    }
                }
            }
        }

        return null;
    }

    private PathRecord GetRecord(Node node)
    {
        if (!records.TryGetValue(node, out PathRecord record))
        {
            record = new PathRecord();
            records.Add(node, record);
        }

        return record;
    }

    private List<Node> Retrace(Node goal)
    {
        path.Clear();

        Node current = goal;

        while (current != null)
        {
            path.Add(current);
            current = GetRecord(current).parent;
        }

        path.Reverse();

        return new List<Node>(path);
    }
}