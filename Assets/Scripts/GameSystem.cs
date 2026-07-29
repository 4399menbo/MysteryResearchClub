using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[DefaultExecutionOrder(-1000)]
public class GameSystem : MonoBehaviour
{
    public static GameSystem gameSystem;
    public language language;
    public PlayerController player;
    public CameraLook cameraLook;
    public 遊戲進度 遊戲進度;
    public talkSystem talkSystem;
    public PanelSystem PanelSystem;
    public AniController AniController;
    public 主UI 主UI;
    public InventorySystem InventorySystem;
    public CraftSystem craftSystem;
    public 手持系統 手持系統;
    public 生物總管 生物總管;
    public GridGenerator 路線網格;
    public PoolSystem poolSystem;
    public Transform 互動Parent;
    public Transform NpcParent;


    private void Awake()
    {
        gameSystem = this;
        遊戲進度 = FindObjectOfType<遊戲進度>();
        language = FindObjectOfType<language>();
        player = FindObjectOfType<PlayerController>();
        cameraLook = FindObjectOfType<CameraLook>();
        talkSystem = FindObjectOfType<talkSystem>();
        AniController = FindObjectOfType<AniController>();
        主UI = FindObjectOfType<主UI>();
        InventorySystem = FindObjectOfType<InventorySystem>();
        craftSystem = FindObjectOfType<CraftSystem>();
        生物總管 = FindObjectOfType<生物總管>();
        路線網格 = FindObjectOfType<GridGenerator>();
        手持系統 = FindObjectOfType<手持系統>();
        poolSystem = FindObjectOfType<PoolSystem>();
        互動Parent = GameObject.Find("互動").transform;
        NpcParent = GameObject.Find("npc").transform;
    }

    public void 開關UI互動(Transform CanvasTransform, bool _bool)
    {
        CanvasGroup canvasGroup = CanvasTransform.GetComponent<CanvasGroup>();
        canvasGroup.interactable = _bool;
        canvasGroup.blocksRaycasts = _bool;
    }

    private void Update()
    {
        生物總管.Run();
        player.Run();
        cameraLook.Run();
        if (GameSystem.gameSystem.PanelSystem.isLock)
        {
            手持系統.Run();
        }
        遊戲進度.Run();
    }
}
