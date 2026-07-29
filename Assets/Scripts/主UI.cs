using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class 主UI : MonoBehaviour
{
    public Transform 主UIcanvas;
    // Start is called before the first frame update
    [Header("鼠標")]
    [SerializeField] Sprite[] 鼠標;
    [SerializeField] Image 鼠標UI;
    Sequence 鼠標seq;
    [Header("互動提示")]
    [SerializeField] HorizontalLayoutGroup 按E互動背景;
    [SerializeField] Text[] 按E互動;
    bool 按E互動_更新過了 = false;

    [Header("撿道具提示")]
    [SerializeField] Transform 撿道具提示背景;
    [SerializeField] Text[] 道具資訊;
    [SerializeField] Image 道具圖片;
    Sequence 撿道具提示背景seq;

    void Start()
    {
        //鼠標動畫
        Vector3 鼠標UI原始大小 = 鼠標UI.transform.localScale;
        鼠標seq = DOTween.Sequence();
        鼠標seq.Append(鼠標UI.transform.DOScale(鼠標UI原始大小 * 0.9f, 0.08f));
        鼠標seq.Append(鼠標UI.transform.DOScale(鼠標UI原始大小 * 1.2f, 0.08f));
        鼠標seq.SetLoops(-1, LoopType.Yoyo);
        鼠標seq.SetAutoKill(false);
        鼠標seq.Pause();

        //撿道具提示
        Vector2 endPos = 撿道具提示背景.GetComponent<RectTransform>().anchoredPosition;
        Vector2 startPos = endPos + Vector2.right * 600f; // 左邊 600 像素
        CanvasGroup image = 撿道具提示背景.GetComponent<CanvasGroup>();
        RectTransform rect = 撿道具提示背景.GetComponent<RectTransform>();

        撿道具提示背景seq = DOTween.Sequence();

        撿道具提示背景seq.Append(
            image.DOFade(1f, 0f) // 一開始設為不透明
        );

        撿道具提示背景seq.Append(
            rect.DOAnchorPos(startPos, 0f)
        );

        撿道具提示背景seq.Append(
            rect.DOAnchorPos(endPos, 0.4f)
                .SetEase(Ease.OutCubic)
        );

        撿道具提示背景seq.AppendInterval(2f); // 停留 2 秒

        撿道具提示背景seq.Append(
            image.DOFade(0f, 0.3f) // 0.3 秒淡出
        );

        撿道具提示背景seq.SetAutoKill(false);
        撿道具提示背景seq.Pause();
    }

    public void set鼠標動畫(int i)
    {
        if (鼠標UI.sprite == 鼠標[i])
        {
            return;
        }
        鼠標UI.sprite = 鼠標[i];

        print("更新主UI");

        if (i == 0)
        {
            按E互動背景.gameObject.SetActive(false);
            鼠標seq.Rewind();
        }
        else
        {
            set按E互動動畫();
            鼠標seq.Restart();
        }
    }

    public void set按E互動動畫()
    {
        按E互動背景.gameObject.SetActive(true);

        if (按E互動_更新過了)
        {
            return;
        }

        string[] s = new string[2];
        s[0] = GameSystem.gameSystem.language.生成文字(
            new 文字翻譯
            {
                中文 = "按",
                英文 = "Press",
                日文 = "操作"
            }
        );
        s[1] = GameSystem.gameSystem.language.生成文字(new 文字翻譯
        {
            中文 = "互動",
            英文 = "to Interact",
            日文 = "調べる"
        });

        按E互動[0].text = s[0];
        按E互動[1].text = s[1];



        RectTransform 按E互動背景rect = 按E互動背景.GetComponent<RectTransform>();
        float width = 0;
        for (int j = 0; j < 按E互動背景.transform.childCount; j++)
        {
            width += 按E互動背景.transform.GetChild(j).GetComponent<RectTransform>().rect.width;
        }


        按E互動背景rect.sizeDelta = new Vector2(
            width + 100,
            按E互動背景rect.sizeDelta.y
        );

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(
       按E互動背景rect);

        按E互動[0].GetComponent<ContentSizeFitter>().enabled = false;
        按E互動[1].GetComponent<ContentSizeFitter>().enabled = false;
        按E互動背景.enabled = false;

        按E互動_更新過了 = true;

    }

    public void 撿到道具UI更新(InventorySlot slot)
    {
        撿道具提示背景.gameObject.SetActive(true);
        道具資訊[0].text = GameSystem.gameSystem.language.生成文字(slot.item.itemName);
        道具資訊[1].text = slot.count.ToString();
        道具圖片.sprite = slot.item.icon;

        撿道具提示背景seq.Restart();

        撿道具提示背景seq.OnComplete(() =>
        {
            撿道具提示背景.gameObject.SetActive(false);
        });
    }
}
