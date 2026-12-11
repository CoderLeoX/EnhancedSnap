using EnhancedSnap.Core.Geometry;

namespace EnhancedSnap.Core.Tests;

public class UnsnapGeometryTests
{
    [Fact]
    public void A_delivered_move_start_can_be_translated_without_losing_the_saved_size()
    {
        var snapped = RectI.FromSize(0, 0, 960, 720);
        var moved = snapped.Offset(30, 22);
        Assert.False(moved.NearlyEquals(snapped, 2));
        Assert.True(UnsnapGeometry.CanRestore(moved, snapped, false));
    }

    [Fact]
    public void A_stale_ungrouped_record_does_not_restore_an_unrelated_resized_window()
    {
        var snapped = RectI.FromSize(0, 0, 960, 720);
        var resized = RectI.FromSize(40, 20, 1200, 800);
        Assert.False(UnsnapGeometry.CanRestore(resized, snapped, false));
        Assert.True(UnsnapGeometry.CanRestore(resized, snapped, true));
        Assert.False(UnsnapGeometry.CanRestore(default, snapped, true));
    }
}
