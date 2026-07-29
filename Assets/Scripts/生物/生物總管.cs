using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 生物總管 : MonoBehaviour
{
    // [SerializeField] 蟑螂管理 蟑螂管理;
    List<生物> 所有生物 = new List<生物>();
    public Transform 生物Parent;

    public 追蹤目標[] 追蹤目標s;

    public void Run()
    {
        生物 creature = null;
        for (int i = 所有生物.Count - 1; i >= 0; i--)
        {
            creature = 所有生物[i];

            if (creature != null && creature.isActiveAndEnabled)
            {
                creature.Run();
            }
        }
    }

    public void Register(生物 creature)
    {
        if (creature == null)
            return;

        // 防止重複註冊
        if (!所有生物.Contains(creature))
        {
            所有生物.Add(creature);
        }
    }

    public void Unregister(生物 creature)
    {
        if (creature == null)
            return;

        所有生物.Remove(creature);
    }

    public Transform 獲得目標(string key)
    {
        Transform _追蹤目標 = null;
        if (key != "")
        {
            for (int i = 0; i < 追蹤目標s.Length; i++)
            {
                if (追蹤目標s[i].key == key)
                {
                    if (追蹤目標s[i].posMode == 追蹤目標.PosMode.parent)
                    {
                        _追蹤目標 = 追蹤目標s[i].target;
                    }
                    else
                    {
                        _追蹤目標 = 追蹤目標s[i].target.GetChild(Random.Range(0, 追蹤目標s[i].target.childCount));
                    }
                    break;
                }
            }
        }

        return _追蹤目標;
    }
    public void 生成生物(生物生成設定 生物生成設定)
    {
        Transform 目標 = 獲得目標(生物生成設定.生物狀態設定.追蹤目標.key);

        for (int i = 0; i < 生物生成設定.count; i++)
        {
            Transform spawnPoint;
            if (生物生成設定.posMode == 生物生成設定.PosMode.child)
            {
                spawnPoint = 生物生成設定.spawnParent.transform.GetChild(Random.Range(0, 生物生成設定.spawnParent.transform.childCount));
            }
            else
            {
                spawnPoint = 生物生成設定.spawnParent.transform;
            }

            // GameObject 生物gameObject = Instantiate(生物生成設定.prefab, spawnPoint.position, Quaternion.identity, 生物Parent);
            GameObject 生物gameObject = GameSystem.gameSystem.poolSystem.GetObject(生物生成設定.生成物, spawnPoint.position, Quaternion.identity, 生物Parent);

            float size = 0;

            if (生物生成設定.scaleMode == 生物生成設定.ScaleMode.Random)
            {
                size = Random.Range(生物生成設定.randomScale.x, 生物生成設定.randomScale.y);
            }
            else
            {
                size = 生物生成設定.randomScale.y;
            }

            生物gameObject.transform.localScale = new Vector3(size, size, size);
            生物 生物 = 生物gameObject.GetComponent<生物>();
            if (生物生成設定.生物狀態設定.生物狀態 == 生物狀態.待機)
            {
                生物.StartIdle();
            }
            else if (生物生成設定.生物狀態設定.生物狀態 == 生物狀態.巡邏)
            {
                生物.SetPath(生物生成設定.生物狀態設定.巡邏路線);
            }
            else
            {

                生物.StartAttack(目標);
            }
            // _生物.GetComponent<生物>().SetPath(0);
        }
    }


    // public void 生成蟑螂()
    // {
    //     for (int i = 0; i < 蟑螂管理.生成總數; i++)
    //     {
    //         Transform spawnPoint = 蟑螂管理.蟑螂生成處parent.GetChild(
    //         Random.Range(0, 蟑螂管理.蟑螂生成處parent.childCount));
    //         GameObject 蟑螂 = Instantiate(蟑螂管理.蟑螂, spawnPoint.position, Quaternion.identity, 生物Parent);
    //         float 蟑螂size = Random.Range(0.7f, 1f);
    //         蟑螂.transform.localScale = new Vector3(蟑螂size, 蟑螂size, 蟑螂size);
    //         蟑螂.GetComponent<生物>().SetPath(0);

    //     }
    //     for (int i = 0; i < 蟑螂管理.生成總數; i++)
    //     {
    //         Transform spawnPoint = 蟑螂管理.蟑螂生成處parent.GetChild(
    //         Random.Range(0, 蟑螂管理.蟑螂生成處parent.childCount));
    //         GameObject 蟑螂 = Instantiate(蟑螂管理.蟑螂, spawnPoint.position, Quaternion.identity, 生物Parent);
    //         float 蟑螂size = Random.Range(0.7f, 1f);
    //         蟑螂.transform.localScale = new Vector3(蟑螂size, 蟑螂size, 蟑螂size);

    //         蟑螂.GetComponent<生物>().SetPath(5);
    //     }
    // }
}
[System.Serializable]
public class 追蹤目標
{
    public string key;
    public Transform target;
    public PosMode posMode;
    public enum PosMode
    {
        parent,
        child
    }
}

[System.Serializable]
public class 生物生成設定
{
    public 生物狀態設定 生物狀態設定;
    // public GameObject prefab;
    public int 生成物;
    public GameObject spawnParent;

    public PosMode posMode = PosMode.child;

    public int count = 1;

    public ScaleMode scaleMode = ScaleMode.Random;

    public Vector2 randomScale = new Vector2(0.8f, 1f);

    public enum ScaleMode
    {
        Fixed,
        Random
    }

    public enum PosMode
    {
        parent,
        child
    }
}

[System.Serializable]
public class 生物狀態設定
{
    public 生物狀態 生物狀態 = 生物狀態.待機;
    public int 巡邏路線;
    public 追蹤目標 追蹤目標;
}