using UnityEngine;

/// <summary>
/// Lab 5 – Transparency Sort Mode (Orthographic/Perspective/Custom Axis)
/// Demonstrates different transparency sort modes.
/// </summary>
public class Lab5_TransparencySortDemo : MonoBehaviour
{
    [Header("Sprites at different Z positions")]
    public SpriteRenderer[] sprites;

    [Header("Camera Reference")]
    public Camera mainCamera;

    [Header("Info Display")]
    [SerializeField] private bool showInfoGUI = true;

    private TransparencySortMode currentMode = TransparencySortMode.Default;

    private void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera != null)
        {
            currentMode = mainCamera.transparencySortMode;
            Debug.Log($"[Lab5] Current Transparency Sort Mode: {currentMode}");
        }

        // Log sprite positions
        if (sprites != null)
        {
            for (int i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] != null)
                    Debug.Log($"[Lab5] Sprite[{i}] '{sprites[i].name}' at Z={sprites[i].transform.position.z}");
            }
        }
    }

    private void Update()
    {
        if (mainCamera == null) return;

        // Press 1-4 to change sort mode
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            mainCamera.transparencySortMode = TransparencySortMode.Default;
            currentMode = TransparencySortMode.Default;
            Debug.Log("[Lab5] Sort Mode: Default");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            mainCamera.transparencySortMode = TransparencySortMode.Orthographic;
            currentMode = TransparencySortMode.Orthographic;
            Debug.Log("[Lab5] Sort Mode: Orthographic");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            mainCamera.transparencySortMode = TransparencySortMode.Perspective;
            currentMode = TransparencySortMode.Perspective;
            Debug.Log("[Lab5] Sort Mode: Perspective");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            mainCamera.transparencySortMode = TransparencySortMode.CustomAxis;
            mainCamera.transparencySortAxis = new Vector3(0, 1, 0); // Sort by Y
            currentMode = TransparencySortMode.CustomAxis;
            Debug.Log("[Lab5] Sort Mode: Custom Axis (0, 1, 0)");
        }
    }

    private void OnGUI()
    {
        if (!showInfoGUI) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 14;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = Color.white;

        string info = "=== Lab 5: Transparency Sort Mode ===\n\n";
        info += $"Current Mode: {currentMode}\n\n";
        info += "Press keys to change mode:\n";
        info += "  [1] Default\n";
        info += "  [2] Orthographic\n";
        info += "  [3] Perspective\n";
        info += "  [4] Custom Axis (Y)\n\n";

        if (sprites != null)
        {
            info += "Sprite positions:\n";
            for (int i = 0; i < Mathf.Min(sprites.Length, 5); i++)
            {
                if (sprites[i] != null)
                    info += $"  {sprites[i].name}: Z={sprites[i].transform.position.z:F1}\n";
            }
        }

        GUI.Box(new Rect(10, 10, 400, 320), info, style);
    }
}
