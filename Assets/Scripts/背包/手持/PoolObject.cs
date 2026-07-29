using UnityEngine;

public class PoolObject : MonoBehaviour
{
    [HideInInspector]
    public int poolIndex;

    // private PoolSystem poolSystem;
    // private PoolObject poolObject;



    // private void Awake()
    // {
    //     poolObject = GetComponent<PoolObject>();
    // }


    public void Init(int index)
    {
        // poolSystem = system;
        poolIndex = index;
    }

    public void Return()
    {
        // if (poolSystem != null)
        // {
        GameSystem.gameSystem.poolSystem.ReturnObject(gameObject);
        // }
        // else
        // {
        //     gameObject.SetActive(false);
        // }
    }




    // private void OnTriggerEnter(Collider other)
    // {
    //     poolObject.Return();
    // }
}