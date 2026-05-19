using UnityEngine;

namespace Empress.XP
{
    public static class TexExt { public static Texture2D WithColor(this Texture2D t, Color c) { t.SetPixel(0, 0, c); t.Apply(); return t; } }
}

