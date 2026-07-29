using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class 互動_開門 : Interactable
{
    // Start is called before the first frame update
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float duration = 0.5f;
    private bool isOpen;
    public override void 執行互動()
    {
        if (isOpen)
        {
            transform.DOLocalRotate(Vector3.zero, duration);
        }
        else
        {
            transform.DOLocalRotate(new Vector3(openAngle, 0, 0), duration);
        }

        isOpen = !isOpen;
    }
}
