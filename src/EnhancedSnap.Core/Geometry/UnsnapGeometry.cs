namespace EnhancedSnap.Core.Geometry;

// During an asynchronous move-start notification, position may already differ from the snapped frame.
// A known group member is still ours; for an ungrouped record require matching dimensions to avoid
// restoring an unrelated stale record when another tool resized the window.
public static class UnsnapGeometry
{
    public static bool CanRestore(RectI current, RectI snapped, bool belongsToGroup, int tolerance = 12) =>
        !current.IsEmpty && !snapped.IsEmpty && (belongsToGroup ||
            (Math.Abs(current.Width - snapped.Width) <= tolerance &&
             Math.Abs(current.Height - snapped.Height) <= tolerance));

    /// <summary>Keep the original horizontal title-bar fraction and vertical grab offset while resizing.</summary>
    public static RectI FrameUnderCursor(RectI snapped, PointI grabbed, PointI cursor, int width, int height)
    {
        double ratio = snapped.Width > 0 ? Math.Clamp((grabbed.X - snapped.Left) / (double)snapped.Width, 0, 1) : 0.5;
        int verticalOffset = Math.Clamp(grabbed.Y - snapped.Top, 0, Math.Max(0, height - 1));
        return RectI.FromSize(cursor.X - (int)Math.Round(ratio * width), cursor.Y - verticalOffset, width, height);
    }
}
