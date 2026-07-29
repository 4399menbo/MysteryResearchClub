
using UnityEngine;


[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("相機突臉位置")]
    public Transform[] 突臉位置1;

    [SerializeField] Animator ani;
    public CharacterController controller;
    [Header("Move")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float crouchSpeed = 1.5f;

    [Header("Jump")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.3f;


    [Header("Crouch")]
    public float standHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchSmooth = 8f;

    public Transform head;
    float headScale;

    //移動
    Vector3 velocity;

    bool isGrounded;
    bool isCrouching;

    [Header("Sit")]
    public float SitHeight = 1.3f;
    // public float SitSmooth = 8f;
    bool isSit;
    public 互動_坐下 互動_坐下;

    [Header("互動物件")]
    Interactable current;
    public Camera playerCamera;

    [SerializeField]
    float interactDistance = 3f;
    //射線忽視對象，用在重疊場景
    LayerMask mask;


    void Start()
    {
        controller = GetComponent<CharacterController>();
        headScale = head.localPosition.y;
        controller.height = standHeight;
        //射線忽視對象
        mask = ~LayerMask.GetMask("mask");


    }

    public void Run()
    {
        // if (Input.GetKeyDown(KeyCode.C))
        // {
        //     GameSystem.gameSystem.生物總管.生成蟑螂();
        // }
        GroundCheck();
        Gravity();

        if (GameSystem.gameSystem.PanelSystem.isLock)
        {
            Move();
            Jump();
            Crouch();
            DetectInteractable();
            互動物件();
        }
        開啟背包();
        身高();
    }

    void GroundCheck()
    {
        isGrounded = false;

        Collider[] hits = Physics.OverlapSphere(
            groundCheck.position,
            groundDistance);

        foreach (Collider hit in hits)
        {
            if (hit.isTrigger)
            {
                continue;
            }
            else if (hit.gameObject.tag == "Player")
            {
                continue;
            }
            isGrounded = true;
            break;
        }
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move =
            transform.right * x +
            transform.forward * z;

        float speed = walkSpeed;

        if (Input.GetKey(KeyCode.LeftShift) && !isCrouching)
        {
            if (isSit)
            {
                isSit = false;
                互動_坐下.起立();
                互動_坐下 = null;
            }

            speed = runSpeed;
        }

        if (isCrouching)
            speed = crouchSpeed;


        //     bool isMoving =
        //  !isSit &&
        //  move.sqrMagnitude > 0.001f;

        //     ani.SetBool("Walk", isMoving);

        //     if (isMoving)
        //     {
        //         ani.SetFloat("MoveSpeed", speed / walkSpeed);
        //     }

        controller.Move(
            (isSit ? 0 : 1) *
            move *
            speed *
            Time.deltaTime
        );
    }

    void Jump()
    {
        if (Input.GetButtonDown("Jump")
            && isGrounded
            && !isCrouching && !isSit)
        {
            velocity.y =
                Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    void Gravity()
    {
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }

    void Crouch()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = true;
        }

        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            if (!Physics.Raycast(head.position,
                Vector3.up,
                1.2f))
            {
                isCrouching = false;
            }
        }


    }

    public void Sit(bool _isSit, 互動_坐下 坐下)
    {
        if (坐下 == 互動_坐下)
        {
            return;
        }

        if (互動_坐下 != null)
        {
            互動_坐下.起立();
        }
        互動_坐下 = 坐下;
        isSit = _isSit;
        controller.enabled = false;
        transform.position = 互動_坐下.pos.transform.position;
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, 互動_坐下.pos.transform.eulerAngles.y, transform.eulerAngles.z);
        playerCamera.transform.eulerAngles = new Vector3(互動_坐下.pos.transform.eulerAngles.x, playerCamera.transform.eulerAngles.y, playerCamera.transform.eulerAngles.z);
        controller.enabled = true;
    }

    void 身高()
    {
        float targetHeight = 0;


        if (isSit)
        {
            targetHeight = SitHeight;
        }
        else if (isCrouching)
        {
            targetHeight = crouchHeight;
        }
        else
        {
            targetHeight = standHeight;
        }
        // isCrouching? crouchHeight : standHeight;

        controller.height = Mathf.Lerp(
            controller.height,
            targetHeight,
            crouchSmooth * Time.deltaTime);


        head.localPosition = new Vector3(0, controller.height * headScale, head.localPosition.z);

        controller.center =
            new Vector3(0, controller.height / 2, 0);
    }

    //物理推倒
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;

        if (rb == null || rb.isKinematic || rb.mass > 25)
            return;

        Vector3 push = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        rb.AddForce(push * 2.5f, ForceMode.Impulse);
    }
    #region  互動
    //互動偵測
    void DetectInteractable()
    {
        Ray ray =
            playerCamera.ViewportPointToRay(
                new Vector3(0.5f, 0.5f));


        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, mask))
        {

            Interactable interactable =
                hit.collider.GetComponent<Interactable>();


            if (interactable != current)
            {
                ClearCurrent();
                current = interactable;

                if (current != null && interactable.enabled)
                {
                    if (current.transform.parent.name == "npc")
                    {
                        SetLayer(current.gameObject, "Outline_NPC");
                    }
                    else
                    {
                        SetLayer(current.gameObject, "Outline");
                    }
                }
            }

        }
        else
        {
            ClearCurrent();
        }

        // Debug.Log(current);
    }

    void ClearCurrent()
    {
        if (current == null)
            return;
        SetLayer(current.gameObject, "Default");

        current = null;
    }
    void SetLayer(GameObject obj, string layer)
    {
        bool 是否改變 = (obj.layer != LayerMask.NameToLayer(layer));
        obj.layer = LayerMask.NameToLayer(layer);


        if (是否改變)
        {
            int 鼠標索引 = 0;
            if (layer == "Default")
            {
                鼠標索引 = 0;
            }
            else
            {
                鼠標索引 = 1;
            }
            GameSystem.gameSystem.主UI.set鼠標動畫(鼠標索引);
        }

        foreach (Transform child in obj.transform)
        {
            SetLayer(child.gameObject, layer);
        }
    }

    public void 互動物件()
    {
        if (Input.GetKeyDown(KeyCode.E) && current != null)
        {
            current.開啟互動();
        }
    }
    #endregion

    public void 開啟背包()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            PanelSystem PanelSystem = GameSystem.gameSystem.PanelSystem;
            PanelSystem.開關背包(PanelSystem.背包);
        }
    }
}