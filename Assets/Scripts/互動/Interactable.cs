using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] 是否只能互動一次 是否只能互動一次;


    public void 開啟互動()
    {
        if (是否只能互動一次.只能互動一次)
        {
            if (是否只能互動一次.已經觸發)
            {
                return;
            }
            else
            {
                是否只能互動一次.已經觸發 = true;
                this.enabled = false;
            }

        }

        執行互動();
    }

    public virtual void 執行互動()
    {
        print("無互動觸發");
    }



}

[System.Serializable]
public class 是否只能互動一次
{
    public bool 只能互動一次;
    public bool 已經觸發;
}



