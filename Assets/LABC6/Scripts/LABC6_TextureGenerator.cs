using UnityEngine;

/// <summary>
/// Tạo placeholder textures cho LABC6.
/// Bao gồm nhân vật pixel art với Idle/Run/Attack sprite sheets.
/// </summary>
public static class LABC6_TextureGenerator
{
    // ==================== BASIC SHAPES ====================

    public static Texture2D CreateSolidTexture(int w, int h, Color c)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var px = new Color[w * h];
        for (int i = 0; i < px.Length; i++) px[i] = c;
        tex.SetPixels(px);
        tex.Apply();
        return tex;
    }

    public static Texture2D CreateCircleTexture(int size, Color color)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size / 2f, c = size / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                tex.SetPixel(x, y, d <= r - 1 ? color : d <= r ? new Color(color.r, color.g, color.b, 0.5f) : Color.clear);
            }
        tex.Apply();
        return tex;
    }

    public static Texture2D CreateTriangleTexture(int size, Color color)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, Color.clear);
        for (int y = 0; y < size; y++)
        {
            int hw = Mathf.RoundToInt((float)y / size * size / 2f);
            int cx = size / 2;
            for (int x = cx - hw; x <= cx + hw; x++)
                if (x >= 0 && x < size) tex.SetPixel(x, y, color);
        }
        tex.Apply();
        return tex;
    }

    public static Texture2D CreateGradientTexture(int w, int h, Color top, Color bot)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++)
        {
            Color c = Color.Lerp(bot, top, (float)y / h);
            for (int x = 0; x < w; x++) tex.SetPixel(x, y, c);
        }
        tex.Apply();
        return tex;
    }

    public static Texture2D CreateStarTexture(int size, Color color)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = size / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - center), dy = Mathf.Abs(y - center);
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                bool on = ((dx < size * 0.08f || dy < size * 0.08f) || Mathf.Abs(dx - dy) < size * 0.06f)
                           && dist < center * 0.9f;
                tex.SetPixel(x, y, on ? new Color(color.r, color.g, color.b, 1f - dist / (center * 0.9f)) : Color.clear);
            }
        tex.Apply();
        return tex;
    }

    // ==================== CHARACTER SPRITE SHEETS ====================

    // Character dimensions (within 64x64 frame)
    // Head: circle at top
    // Body: rectangle in middle
    // Arms: thin rectangles on sides
    // Legs: two rectangles at bottom

    static Color skinColor = new Color(0.95f, 0.76f, 0.56f);
    static Color bodyColor = new Color(0.2f, 0.5f, 0.85f);  // Blue shirt
    static Color pantsColor = new Color(0.25f, 0.25f, 0.35f); // Dark pants
    static Color shoeColor = new Color(0.5f, 0.25f, 0.1f);    // Brown shoes
    static Color hairColor = new Color(0.3f, 0.2f, 0.1f);     // Brown hair
    static Color eyeColor = Color.white;

    /// <summary>Idle sprite sheet: 4 frames, subtle breathing</summary>
    public static Texture2D CreateIdleSpriteSheet(int fw, int fh, int frames)
    {
        var tex = MakeSheet(fw, fh, frames);
        for (int f = 0; f < frames; f++)
        {
            // Breathing: body moves up 1px on frames 1,2
            int breathY = (f == 1 || f == 2) ? 1 : 0;
            // Arms slightly down on breath-in
            int armY = (f == 1 || f == 2) ? -1 : 0;

            DrawCharacter(tex, f * fw, fw, fh,
                legLAngle: 0, legRAngle: 0,       // Legs straight
                armLAngle: -10 + armY * 3,          // Arms at sides
                armRAngle: 10 - armY * 3,
                bodyOffsetY: breathY);
        }
        tex.Apply();
        return tex;
    }

    /// <summary>Run sprite sheet: 6 frames, legs cycling</summary>
    public static Texture2D CreateRunSpriteSheet(int fw, int fh, int frames)
    {
        var tex = MakeSheet(fw, fh, frames);

        // Leg/arm angles for run cycle
        int[] legL = { -30, -15, 10, 30, 15, -10 };
        int[] legR = { 10, 30, 15, -10, -30, -15 };
        int[] armL = { 20, 10, -15, -25, -10, 10 };
        int[] armR = { -25, -10, 10, 20, 10, -15 };
        int[] bounceY = { 0, 2, 3, 2, 0, -1 };

        for (int f = 0; f < frames; f++)
        {
            int i = f % 6;
            DrawCharacter(tex, f * fw, fw, fh,
                legLAngle: legL[i], legRAngle: legR[i],
                armLAngle: armL[i], armRAngle: armR[i],
                bodyOffsetY: bounceY[i]);
        }
        tex.Apply();
        return tex;
    }

    /// <summary>Attack sprite sheet: 4 frames, arm swing</summary>
    public static Texture2D CreateAttackSpriteSheet(int fw, int fh, int frames)
    {
        var tex = MakeSheet(fw, fh, frames);

        // Attack: wind up → swing → full extend → return
        int[] armR = { -30, -70, 80, 30 };     // Right arm swings forward
        int[] armL = { -10, -20, -5, -10 };     // Left arm stays
        int[] bodyLean = { 0, -1, 2, 0 };       // Body leans forward
        bool[] showSword = { false, true, true, false };

        for (int f = 0; f < Mathf.Min(frames, 4); f++)
        {
            DrawCharacter(tex, f * fw, fw, fh,
                legLAngle: -5, legRAngle: 5 + bodyLean[f] * 3,
                armLAngle: armL[f], armRAngle: armR[f],
                bodyOffsetY: bodyLean[f],
                drawSword: showSword[f],
                swordAngle: armR[f]);
        }
        tex.Apply();
        return tex;
    }

    /// <summary>Generic character sprite sheet (for Lab 3/4 slicing demos)</summary>
    public static Texture2D CreateCharacterSpriteSheet(int fw, int fh, int frameCount, Color tint)
    {
        // Reuse run cycle for the generic sheet
        var tex = MakeSheet(fw, fh, frameCount);
        int[] legL = { -30, -15, 10, 30, 15, -10 };
        int[] legR = { 10, 30, 15, -10, -30, -15 };

        for (int f = 0; f < frameCount; f++)
        {
            int i = f % 6;
            DrawCharacter(tex, f * fw, fw, fh,
                legLAngle: legL[i], legRAngle: legR[i],
                armLAngle: 15 - i * 5, armRAngle: -15 + i * 5,
                bodyOffsetY: (i == 2 || i == 3) ? 2 : 0,
                tintOverride: tint);
        }
        tex.Apply();
        return tex;
    }

    // ==================== CHARACTER DRAWING ====================

    private static Texture2D MakeSheet(int fw, int fh, int frames)
    {
        var tex = new Texture2D(fw * frames, fh, TextureFormat.RGBA32, false);
        var clear = new Color[fw * frames * fh];
        for (int i = 0; i < clear.Length; i++) clear[i] = Color.clear;
        tex.SetPixels(clear);
        return tex;
    }

    private static void DrawCharacter(Texture2D tex, int ox, int fw, int fh,
        int legLAngle, int legRAngle, int armLAngle, int armRAngle,
        int bodyOffsetY = 0, bool drawSword = false, int swordAngle = 0,
        Color? tintOverride = null)
    {
        int cx = ox + fw / 2;
        int baseY = 6; // feet start here

        Color body = tintOverride ?? bodyColor;
        Color skin = tintOverride != null ? Lighter(tintOverride.Value, 0.3f) : skinColor;
        Color pants = tintOverride != null ? Darker(tintOverride.Value, 0.3f) : pantsColor;
        Color shoes = tintOverride != null ? Darker(tintOverride.Value, 0.5f) : shoeColor;
        Color hair = tintOverride != null ? Darker(tintOverride.Value, 0.4f) : hairColor;

        // ===== LEGS (from base up) =====
        int legLen = 14;
        int legW = 4;

        // Left leg
        DrawRotatedRect(tex, cx - 4, baseY + bodyOffsetY, legW, legLen, legLAngle, pants, ox, fw, fh);
        // Left foot
        DrawRotatedRect(tex, cx - 4 + AngleOffsetX(legLAngle, legLen),
            baseY + bodyOffsetY + AngleOffsetY(legLAngle, legLen) - 3,
            5, 3, 0, shoes, ox, fw, fh);

        // Right leg
        DrawRotatedRect(tex, cx + 2, baseY + bodyOffsetY, legW, legLen, legRAngle, pants, ox, fw, fh);
        // Right foot
        DrawRotatedRect(tex, cx + 2 + AngleOffsetX(legRAngle, legLen),
            baseY + bodyOffsetY + AngleOffsetY(legRAngle, legLen) - 3,
            5, 3, 0, shoes, ox, fw, fh);

        // ===== BODY/TORSO =====
        int bodyY = baseY + 14 + bodyOffsetY;
        int bodyW = 16;
        int bodyH = 16;
        FillRect(tex, cx - bodyW / 2, bodyY, bodyW, bodyH, body, ox, fw, fh);

        // Belt line
        FillRect(tex, cx - bodyW / 2, bodyY, bodyW, 3, Darker(body, 0.2f), ox, fw, fh);

        // ===== ARMS =====
        int armLen = 14;
        int armW = 4;
        int shoulderY = bodyY + bodyH - 3;

        // Left arm
        DrawRotatedRect(tex, cx - bodyW / 2 - 2, shoulderY, armW, armLen, armLAngle, skin, ox, fw, fh);

        // Right arm
        DrawRotatedRect(tex, cx + bodyW / 2 - 1, shoulderY, armW, armLen, armRAngle, skin, ox, fw, fh);

        // Sword (during attack)
        if (drawSword)
        {
            int swordStartX = cx + bodyW / 2 + AngleOffsetX(armRAngle, armLen);
            int swordStartY = shoulderY + AngleOffsetY(armRAngle, armLen);
            DrawRotatedRect(tex, swordStartX, swordStartY, 2, 12, swordAngle + 20,
                new Color(0.8f, 0.8f, 0.9f), ox, fw, fh);
            // Sword tip (bright)
            DrawRotatedRect(tex, swordStartX + AngleOffsetX(swordAngle + 20, 10),
                swordStartY + AngleOffsetY(swordAngle + 20, 10), 3, 3, 0,
                new Color(1f, 1f, 0.5f), ox, fw, fh);
        }

        // ===== HEAD =====
        int headR = 8;
        int headCX = cx;
        int headCY = bodyY + bodyH + headR;
        FillCircle(tex, headCX, headCY, headR, skin, ox, fw, fh);

        // Hair (top of head)
        FillCircle(tex, headCX, headCY + 3, headR - 1, hair, ox, fw, fh);
        // Cut bottom of hair to show face
        FillRect(tex, headCX - headR, headCY - headR, headR * 2, headR, skin, ox, fw, fh);

        // Eyes
        int eyeY = headCY + 1;
        FillRect(tex, headCX - 4, eyeY, 2, 2, eyeColor, ox, fw, fh);
        FillRect(tex, headCX + 2, eyeY, 2, 2, eyeColor, ox, fw, fh);
        // Pupils
        FillRect(tex, headCX - 3, eyeY, 1, 1, Color.black, ox, fw, fh);
        FillRect(tex, headCX + 3, eyeY, 1, 1, Color.black, ox, fw, fh);

        // Mouth
        FillRect(tex, headCX - 2, headCY - 2, 4, 1, Darker(skin, 0.3f), ox, fw, fh);
    }

    // ==================== DRAWING PRIMITIVES ====================

    private static void FillRect(Texture2D tex, int x0, int y0, int w, int h, Color c,
        int clipOx, int clipW, int clipH)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++)
                SafeSetPixel(tex, x, y, c, clipOx, clipW, clipH);
    }

    private static void FillCircle(Texture2D tex, int cx, int cy, int r, Color c,
        int clipOx, int clipW, int clipH)
    {
        for (int y = cy - r; y <= cy + r; y++)
            for (int x = cx - r; x <= cx + r; x++)
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                    SafeSetPixel(tex, x, y, c, clipOx, clipW, clipH);
    }

    private static void DrawRotatedRect(Texture2D tex, int pivotX, int pivotY,
        int w, int h, int angleDeg, Color c, int clipOx, int clipW, int clipH)
    {
        float rad = angleDeg * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);

        for (int ly = 0; ly < h; ly++)
        {
            for (int lx = -w / 2; lx < w / 2 + 1; lx++)
            {
                int rx = Mathf.RoundToInt(pivotX + lx * cos - ly * sin);
                int ry = Mathf.RoundToInt(pivotY + lx * sin + ly * cos);
                SafeSetPixel(tex, rx, ry, c, clipOx, clipW, clipH);
            }
        }
    }

    private static void SafeSetPixel(Texture2D tex, int x, int y, Color c,
        int clipOx, int clipW, int clipH)
    {
        if (x >= clipOx && x < clipOx + clipW && y >= 0 && y < clipH && x < tex.width)
            tex.SetPixel(x, y, c);
    }

    private static int AngleOffsetX(int angleDeg, int length)
    {
        return Mathf.RoundToInt(-Mathf.Sin(angleDeg * Mathf.Deg2Rad) * length);
    }

    private static int AngleOffsetY(int angleDeg, int length)
    {
        return Mathf.RoundToInt(Mathf.Cos(angleDeg * Mathf.Deg2Rad) * length);
    }

    private static Color Lighter(Color c, float amount)
    {
        return new Color(
            Mathf.Min(1, c.r + amount),
            Mathf.Min(1, c.g + amount),
            Mathf.Min(1, c.b + amount), c.a);
    }

    private static Color Darker(Color c, float amount)
    {
        return new Color(
            Mathf.Max(0, c.r - amount),
            Mathf.Max(0, c.g - amount),
            Mathf.Max(0, c.b - amount), c.a);
    }
}
