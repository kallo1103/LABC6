using UnityEngine;

/// <summary>
/// Lab 3 – Sprite Editor: Multiple Sprite Mode + Manual Slicing
/// Displays sliced sprites and pivot information.
/// </summary>
public class Lab3_ManualSliceDemo : MonoBehaviour
{
    [Header("Sliced Sprites")]
    [Tooltip("Array of sprite renderers from manual slicing")]
    public SpriteRenderer[] slicedSprites;

    [Header("Info Display")]
    [SerializeField] private bool showInfoGUI = true;

    private void Start()
    {
        if (slicedSprites != null)
        {
            for (int i = 0; i < slicedSprites.Length; i++)
            {
                if (slicedSprites[i] != null && slicedSprites[i].sprite != null)
                {
                    Sprite s = slicedSprites[i].sprite;
                    Debug.Log($"[Lab3] Sprite '{s.name}' - Rect: {s.rect}, Pivot: {s.pivot}");
                }
            }
        }
    }

    private void OnGUI()
    {
        if (!showInfoGUI) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 13;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = Color.white;

        string info = "=== Lab 3: Manual Slicing Demo ===\n\n";
        info += "Steps:\n";
        info += "1. Set Sprite Mode = Multiple\n";
        info += "2. Open Sprite Editor\n";
        info += "3. Create rectangle selections (manual)\n";
        info += "4. Use Trim to fit transparency\n";
        info += "5. Set Pivot: Center (normal) / Bottom-Center (character)\n\n";

        if (slicedSprites != null)
        {
            info += $"Sliced Sprites Count: {slicedSprites.Length}\n";
            for (int i = 0; i < Mathf.Min(slicedSprites.Length, 6); i++)
            {
                if (slicedSprites[i] != null && slicedSprites[i].sprite != null)
                {
                    Sprite s = slicedSprites[i].sprite;
                    info += $"  [{i}] {s.name} - Pivot: ({s.pivot.x:F0}, {s.pivot.y:F0})\n";
                }
            }
        }

        GUI.Box(new Rect(10, 10, 450, 280), info, style);
    }
}
