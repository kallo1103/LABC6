using UnityEngine;

/// <summary>
/// Mini Project – 2D Character Controller
/// Nhân vật đi trên mặt đất, Idle/Run/Attack animations qua Animator.
/// Animator Controller swap sprites từ sprite sheets (chân tay chuyển động).
/// </summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class MiniProject_CharacterController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("FX")]
    [Tooltip("Attack FX – hiện khi Attack, Sorting Layer: FX")]
    public GameObject attackFXObject;
    [SerializeField] private float fxDuration = 0.4f;

    [Header("Info Display")]
    [SerializeField] private bool showInfoGUI = true;

    // Components
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // Animator parameter hashes (optimized – Lab 8)
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    // State
    private float currentSpeed;
    private string currentState = "Idle";
    private float fxTimer;
    private float previousSpeed = -1f;
    private bool isAttacking;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Debug.Log("[MiniProject] 2D Character Showcase – Chapter 6");
        Debug.Log("[MiniProject] ← → Arrow Keys: Move | Space: Attack");

        if (attackFXObject != null)
            attackFXObject.SetActive(false);
    }

    private void Update()
    {
        HandleMovement();
        HandleAttack();
        HandleFX();
    }

    // ====== MOVEMENT ======
    private void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        currentSpeed = Mathf.Abs(h);

        if (currentSpeed > 0.01f)
        {
            // Di chuyển ngang, giữ Y cố định (đi trên mặt đất)
            Vector3 pos = transform.position;
            pos.x += h * moveSpeed * Time.deltaTime;
            transform.position = pos;

            // Flip sprite theo hướng
            spriteRenderer.flipX = h < 0;
        }

        // Optimized: chỉ set khi giá trị thay đổi (Lab 8)
        if (!Mathf.Approximately(currentSpeed, previousSpeed))
        {
            animator.SetFloat(SpeedHash, currentSpeed);
            previousSpeed = currentSpeed;
        }

        if (!isAttacking)
            currentState = currentSpeed > 0.1f ? "Run" : "Idle";
    }

    // ====== ATTACK ======
    private void HandleAttack()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isAttacking)
        {
            animator.SetTrigger(AttackHash);
            currentState = "Attack";
            isAttacking = true;

            // Hiện FX sprite
            if (attackFXObject != null)
            {
                attackFXObject.SetActive(true);
                float dir = spriteRenderer.flipX ? -1f : 1f;
                attackFXObject.transform.localPosition = new Vector3(dir * 0.5f, 0.1f, 0f);
                attackFXObject.transform.localRotation =
                    Quaternion.Euler(0, 0, Random.Range(-30f, 30f));
                fxTimer = fxDuration;
            }

            Invoke(nameof(EndAttack), fxDuration + 0.1f);
        }
    }

    private void EndAttack()
    {
        isAttacking = false;
    }

    // ====== FX TIMER ======
    private void HandleFX()
    {
        if (fxTimer > 0)
        {
            fxTimer -= Time.deltaTime;

            if (attackFXObject != null && attackFXObject.activeSelf)
            {
                float t = fxTimer / fxDuration;
                attackFXObject.transform.localScale = Vector3.one * Mathf.Lerp(0.2f, 1.2f, t);
            }

            if (fxTimer <= 0 && attackFXObject != null)
                attackFXObject.SetActive(false);
        }
    }

    // ====== INFO GUI ======
    private void OnGUI()
    {
        if (!showInfoGUI) return;

        GUIStyle box = new GUIStyle(GUI.skin.box)
        {
            fontSize = 13,
            alignment = TextAnchor.UpperLeft
        };
        box.normal.textColor = Color.white;

        string info =
            "<b>★ Mini Project: 2D Character Showcase ★</b>\n\n" +
            $"State: <b>{currentState}</b>  |  Speed: {currentSpeed:F1}\n" +
            $"Position: ({transform.position.x:F1}, {transform.position.y:F1})\n\n" +
            "<b>Controls:</b>\n" +
            "  ← → Arrow Keys  →  Move (Run)\n" +
            "  Space  →  Attack (vung kiếm + FX)\n\n" +
            "<b>Chapter 6 Features:</b>\n" +
            "  ✓ Sprite Sheet sliced → Animation frames\n" +
            "  ✓ Animator: Idle/Run/Attack (sprite-swap)\n" +
            "  ✓ Sorting Layers: BG < Player < FX\n" +
            "  ✓ FX Sprite trên Player khi Attack\n" +
            "  ✓ Animator.StringToHash optimization";

        GUI.Box(new Rect(10, 10, 380, 280), info, box);
    }
}
