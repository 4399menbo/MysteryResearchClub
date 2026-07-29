using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ArrowAni : MonoBehaviour
{
    // Start is called before the first frame update
    public RectTransform 下arrow;
    public RectTransform 右arrow;
    void Start()
    {
        下arrow.DOAnchorPosY(
            下arrow.anchoredPosition.y + 8f,
            0.8f)
        .SetEase(Ease.InOutSine)
        .SetLoops(-1, LoopType.Yoyo);


        右arrow.DOAnchorPosX(
            右arrow.anchoredPosition.x + 8f,
            0.8f)
        .SetEase(Ease.InOutSine)
        .SetLoops(-1, LoopType.Yoyo);
    }
}
