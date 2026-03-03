using UnityEngine;

/// <summary>
/// Lab 6 – Tạo Animation Clip đầu tiên (Record vs Preview)
/// Demonstrates animation clip creation with keyframes.
/// Attach to a Player GameObject with SpriteRenderer.
/// </summary>
public class Lab6_AnimationClipDemo : MonoBehaviour
{
    [Header("Info Display")]
    [SerializeField] private bool showInfoGUI = true;

    private void Start()
    {
        Debug.Log("[Lab6] Animation Clip Demo");
        Debug.Log("[Lab6] This GameObject should have an Animator with Idle.anim");
        Debug.Log("[Lab6] Open Animation Window (Window > Animation > Animation)");
    }

    private void OnGUI()
    {
        if (!showInfoGUI) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 13;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = Color.white;

        string info = "=== Lab 6: Animation Clip (Record vs Preview) ===\n\n";
        info += "Record Mode (Red Circle):\n";
        info += "• Any property change auto-creates keyframe\n";
        info += "• Changes are recorded at current time\n";
        info += "• Convenient for quick animation authoring\n\n";
        info += "Preview Mode (Blue Triangle):\n";
        info += "• Can scrub through timeline\n";
        info += "• Must manually add keyframes (right-click)\n";
        info += "• Better for precise editing\n\n";
        info += "Steps:\n";
        info += "1. Select this GameObject\n";
        info += "2. Open Animation Window\n";
        info += "3. Select Idle clip\n";
        info += "4. Toggle Record mode\n";
        info += "5. Move playhead, change Position\n";
        info += "6. Keyframes auto-created!";

        GUI.Box(new Rect(10, 10, 460, 340), info, style);
    }
}
