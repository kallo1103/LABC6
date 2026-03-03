using UnityEngine;

/// <summary>
/// Lab 4 – Sprite Editor: Automatic/Grid Slicing + Edit Outline
/// Demonstrates auto/grid slicing and outline editing.
/// </summary>
public class Lab4_AutoSliceOutlineDemo : MonoBehaviour
{
    [Header("Auto-Sliced Sprites")]
    [Tooltip("Sprites sliced with Automatic method")]
    public SpriteRenderer[] autoSlicedSprites;

    [Header("Grid-Sliced Sprites")]
    [Tooltip("Sprites sliced with Grid method")]
    public SpriteRenderer[] gridSlicedSprites;

    [Header("Info Display")]
    [SerializeField] private bool showInfoGUI = true;

    private void Start()
    {
        Debug.Log("[Lab4] Auto/Grid Slicing + Outline Editing Demo");
        if (autoSlicedSprites != null)
            Debug.Log($"[Lab4] Auto-sliced sprites: {autoSlicedSprites.Length}");
        if (gridSlicedSprites != null)
            Debug.Log($"[Lab4] Grid-sliced sprites: {gridSlicedSprites.Length}");
    }

    private void OnGUI()
    {
        if (!showInfoGUI) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 13;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = Color.white;

        string info = "=== Lab 4: Auto/Grid Slicing + Edit Outline ===\n\n";
        info += "Slicing Methods:\n";
        info += "• Automatic: slices by transparency\n";
        info += "• Grid by Cell Size: fixed-size grid\n";
        info += "• Grid by Cell Count: divide into N×M cells\n\n";
        info += "Edit Outline:\n";
        info += "• Reduces mesh complexity\n";
        info += "• Fewer vertices = better performance\n";
        info += "• Use when sprite has complex shape\n\n";

        int autoCount = autoSlicedSprites != null ? autoSlicedSprites.Length : 0;
        int gridCount = gridSlicedSprites != null ? gridSlicedSprites.Length : 0;
        info += $"Auto-sliced: {autoCount} sprites\n";
        info += $"Grid-sliced: {gridCount} sprites";

        GUI.Box(new Rect(10, 10, 450, 280), info, style);
    }
}
