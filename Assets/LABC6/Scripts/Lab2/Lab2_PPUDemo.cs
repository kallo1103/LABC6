using UnityEngine;

/// <summary>
/// Lab 2 – Import Texture → Sprite (2D and UI) + Pixels Per Unit
/// Demonstrates how PPU affects sprite size in scene.
/// </summary>
public class Lab2_PPUDemo : MonoBehaviour
{
    [Header("PPU Comparison")]
    [Tooltip("Sprite with PPU = 100 (default)")]
    public SpriteRenderer spritePPU100;

    [Tooltip("Sprite with PPU = 50 (appears larger)")]
    public SpriteRenderer spritePPU50;

    [Tooltip("Sprite Sheet reference")]
    public SpriteRenderer spriteSheetRef;

    [Header("Info Display")]
    [SerializeField] private bool showInfoGUI = true;

    private void Start()
    {
        if (spritePPU100 != null && spritePPU100.sprite != null)
            Debug.Log($"[Lab2] PPU 100 - Sprite Size: {spritePPU100.sprite.rect.size}, World Size: {spritePPU100.bounds.size}");
        if (spritePPU50 != null && spritePPU50.sprite != null)
            Debug.Log($"[Lab2] PPU 50 - Sprite Size: {spritePPU50.sprite.rect.size}, World Size: {spritePPU50.bounds.size}");
    }

    private void OnGUI()
    {
        if (!showInfoGUI) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 14;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = Color.white;

        string info = "=== Lab 2: Pixels Per Unit (PPU) Demo ===\n\n";
        info += "PPU = Pixels Per Unit\n";
        info += "Higher PPU → smaller sprite in world\n";
        info += "Lower PPU → larger sprite in world\n\n";

        if (spritePPU100 != null && spritePPU100.sprite != null)
            info += $"PPU 100: {spritePPU100.sprite.rect.width}x{spritePPU100.sprite.rect.height}px → {spritePPU100.bounds.size} units\n";
        if (spritePPU50 != null && spritePPU50.sprite != null)
            info += $"PPU 50:  {spritePPU50.sprite.rect.width}x{spritePPU50.sprite.rect.height}px → {spritePPU50.bounds.size} units\n";

        info += "\n→ Import Settings: Texture Type = Sprite (2D and UI)";

        GUI.Box(new Rect(10, 10, 500, 200), info, style);
    }
}
