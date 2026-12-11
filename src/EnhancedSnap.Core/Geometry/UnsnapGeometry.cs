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
}
