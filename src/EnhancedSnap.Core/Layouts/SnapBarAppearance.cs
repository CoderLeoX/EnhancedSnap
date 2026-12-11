namespace EnhancedSnap.Core.Layouts;

/// <summary>Top drag bar tint: clear enough to see the live acrylic backdrop, opaque when it is not available.</summary>
public static class SnapBarAppearance
{
    public static byte TintAlpha(bool acrylic, bool dark) =>
        !acrylic ? (byte)255 : dark ? (byte)180 : (byte)160;
}
