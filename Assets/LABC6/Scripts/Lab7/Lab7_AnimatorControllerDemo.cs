using UnityEngine;

/// <summary>
/// Lab 7 – Animator Controller: State, Transition, Parameters
/// Controls Animator states via input.
/// Requires Animator with states: Idle, Run, Attack
/// Parameters: float Speed, trigger Attack
/// </summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class Lab7_AnimatorControllerDemo : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;

    [Header("Info Display")]
    [SerializeField] private bool showInfoGUI = true;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // Cached parameter hashes for performance (Lab 8 concept)
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private float currentSpeed;
    private string currentState = "Idle";

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Debug.Log("[Lab7] Animator Controller Demo");
        Debug.Log("[Lab7] Use Arrow Keys / A,D to move");
        Debug.Log("[Lab7] Press Space to attack");
    }

    private void Update()
    {
        // Read horizontal input
        float horizontal = Input.GetAxis("Horizontal");
        currentSpeed = Mathf.Abs(horizontal);

        // Move the character
        if (Mathf.Abs(horizontal) > 0.01f)
        {
            transform.Translate(Vector3.right * horizontal * moveSpeed * Time.deltaTime);

            // Flip sprite based on direction
            if (horizontal < 0)
                spriteRenderer.flipX = true;
            else if (horizontal > 0)
                spriteRenderer.flipX = false;
        }

        // Set Speed parameter
        animator.SetFloat(SpeedHash, currentSpeed);

        // Determine current state
        if (currentSpeed > 0.1f)
            currentState = "Run";
        else
            currentState = "Idle";

        // Attack trigger
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetTrigger(AttackHash);
            currentState = "Attack";
            Debug.Log("[Lab7] Attack triggered!");
        }
    }

    private void OnGUI()
    {
        if (!showInfoGUI) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 14;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = Color.white;

        string info = "=== Lab 7: Animator Controller Demo ===\n\n";
        info += $"Current State: {currentState}\n";
        info += $"Speed: {currentSpeed:F2}\n\n";
        info += "Controls:\n";
        info += "  Arrow Keys / A,D → Move (Run)\n";
        info += "  Space → Attack\n\n";
        info += "Transitions:\n";
        info += "  Idle → Run: Speed > 0.1\n";
        info += "  Run → Idle: Speed <= 0.1\n";
        info += "  Any State → Attack: trigger";

        GUI.Box(new Rect(10, 10, 400, 260), info, style);
    }
}
