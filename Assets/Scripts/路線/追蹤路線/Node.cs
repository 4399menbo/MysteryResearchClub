using System.Collections.Generic;
using UnityEngine;

public class Node
{
    public Vector3Int index;
    //高度
    public int height;
    public Vector3 position;
    //實際已移動的代價
    // public float g;
    // //預估剩餘的代價
    // public float h;
    // //總代價
    // public float f => g + h;
    // //我是從哪一個節點走過來的
    // public Node parent;

    public List<Node> neighbors = new List<Node>();

    public Node(Vector3Int index, Vector3 position)
    {
        this.index = index;
        this.position = position;
    }
}

public class PathRecord
{
    public float g = float.MaxValue;
    public float h;
    public float f => g + h;

    public Node parent;

}