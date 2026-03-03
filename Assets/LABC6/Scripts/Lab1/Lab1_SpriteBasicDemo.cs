using UnityEngine;

/// <summary>
/// Lab 1 – Sprite Creator & Sprite Renderer (Placeholder → Asset thật)
/// Demonstrates Sorting Layers and Order in Layer.
/// </summary>
public class Lab1_SpriteBasicDemo : MonoBehaviour
{
    [Header("Sprite Renderers")]
    [Tooltip("Background sprite renderer")]
    public SpriteRenderer backgroundRenderer;

    [Tooltip("Player sprite renderer")]
    public SpriteRenderer playerRenderer;

    [Tooltip("FX sprite renderer")]
    public SpriteRenderer fxRenderer;

    [Header("Info Display")]
    [SerializeField] private bool showInfoGUI = true;

    private void Start()
    {
        // Log sorting info
        if (backgroundRenderer != null)
            Debug.Log($"[Lab1] Background - Layer: {backgroundRenderer.sortingLayerName}, Order: {backgroundRenderer.sortingOrder}");
        if (playerRenderer != null)
            Debug.Log($"[Lab1] Player - Layer: {playerRenderer.sortingLayerName}, Order: {playerRenderer.sortingOrder}");
        if (fxRenderer != null)
            Debug.Log($"[Lab1] FX - Layer: {fxRenderer.sortingLayerName}, Order: {fxRenderer.sortingOrder}");
    }

    private void OnGUI()
    {
        if (!showInfoGUI) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 14;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = Color.white;

        string info = "=== Lab 1: Sprite Creator & Sprite Renderer ===\n";
        info += "Sorting Layers: Background < Player < FX\n\n";

        if (backgroundRenderer != null)
            info += $"Background: Layer={backgroundRenderer.sortingLayerName}, Order={backgroundRenderer.sortingOrder}\n";
        if (playerRenderer != null)
            info += $"Player: Layer={playerRenderer.sortingLayerName}, Order={playerRenderer.sortingOrder}\n";
        if (fxRenderer != null)
            info += $"FX: Layer={fxRenderer.sortingLayerName}, Order={fxRenderer.sortingOrder}\n";

        info += "\nNote: Replace placeholder sprites with real assets\n";
        info += "by dragging sprites into the Sprite Renderer component.";

        GUI.Box(new Rect(10, 10, 450, 180), info, style);
    }
}
