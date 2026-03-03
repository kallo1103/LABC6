using UnityEngine;

/// <summary>
/// Lab 8 – Animation điều khiển bằng Script (Animator API)
/// Demonstrates optimized Animator API usage.
/// Uses StringToHash and avoids redundant SetFloat calls.
/// </summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class Lab8_AnimatorAPIDemo : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;

    [Header("Optimization Settings")]
    [Tooltip("Enable optimized parameter setting (avoid redundant calls)")]
    [SerializeField] private bool useOptimization = true;

    [Header("Info Display")]
    [SerializeField] private bool showInfoGUI = true;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // === Animator.StringToHash for performance ===
    // Converting string to hash once is much faster than using strings every frame
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    // Cache previous values to avoid redundant calls
    private float previousSpeed = -1f;
    private bool previousGrounded = true;

    private float currentSpeed;
    private int setFloatCallCount;
    private int skippedCallCount;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Debug.Log("[Lab8] Animator API Optimization Demo");
        Debug.Log("[Lab8] Toggle optimization with [O] key");
    }

    private void Update()
    {
        // Toggle optimization
        if (Input.GetKeyDown(KeyCode.O))
        {
            useOptimization = !useOptimization;
            Debug.Log($"[Lab8] Optimization: {(useOptimization ? "ON" : "OFF")}");
            // Reset counters
            setFloatCallCount = 0;
            skippedCallCount = 0;
        }

        float horizontal = Input.GetAxis("Horizontal");
        currentSpeed = Mathf.Abs(horizontal);

        // Move
        if (Mathf.Abs(horizontal) > 0.01f)
        {
            transform.Translate(Vector3.right * horizontal * moveSpeed * Time.deltaTime);
            if (horizontal < 0)
                spriteRenderer.flipX = true;
            else if (horizontal > 0)
                spriteRenderer.flipX = false;
        }

        // === Optimized vs Non-Optimized ===
        if (useOptimization)
        {
            // Only call SetFloat if value actually changed
            if (!Mathf.Approximately(currentSpeed, previousSpeed))
            {
                animator.SetFloat(SpeedHash, currentSpeed);
                previousSpeed = currentSpeed;
                setFloatCallCount++;
            }
            else
            {
                skippedCallCount++;
            }
        }
        else
        {
            // Non-optimized: calls every frame regardless
            animator.SetFloat(SpeedHash, currentSpeed);
            setFloatCallCount++;
        }

        // Attack
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetTrigger(AttackHash);
            Debug.Log("[Lab8] Attack triggered (using StringToHash)");
        }
    }

    private void OnGUI()
    {
        if (!showInfoGUI) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 13;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = Color.white;

        string info = "=== Lab 8: Animator API Optimization ===\n\n";
        info += $"Optimization: {(useOptimization ? "ON ✓" : "OFF ✗")}  [Press O to toggle]\n\n";
        info += "Animator.StringToHash usage:\n";
        info += $"  SpeedHash = {SpeedHash}\n";
        info += $"  AttackHash = {AttackHash}\n\n";
        info += $"SetFloat calls: {setFloatCallCount}\n";
        info += $"Skipped (optimized): {skippedCallCount}\n";
        info += $"Current Speed: {currentSpeed:F2}\n\n";
        info += "Controls: Arrow Keys / A,D to move\n";
        info += "          Space to attack\n";
        info += "          O to toggle optimization";

        GUI.Box(new Rect(10, 10, 420, 300), info, style);
    }
}
