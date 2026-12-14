using Rectangles.Core.Enums;
using Rectangles.Core.Models;
using Rectangles.Core.Services;

namespace Rectangles.Tests.Services;

public class ExtremeCoordinateTests
{
    // These two rectangles share a full side at X = 0.
    //
    //     int.MaxValue  +---------*---------+
    //                   |  Left   #  Right  |    # spans 4,294,967,295 units
    //     int.MinValue  +---------*---------+
    //                             0
    private static readonly Rectangle Left = new(
        new Point(int.MinValue, int.MinValue),
        new Point(0, int.MaxValue));

    private static readonly Rectangle Right = new(
        new Point(0, int.MinValue),
        new Point(int.MaxValue, int.MaxValue));

    [Fact]
    public void Contains_OneUnitAtUpperLimitFits()
    {
        var corner = new Rectangle(
            new Point(int.MaxValue - 1, int.MaxValue - 1),
            new Point(int.MaxValue, int.MaxValue));

        Assert.True(RectangleAnalyzer.Contains(Right, corner));
        Assert.False(RectangleAnalyzer.Contains(corner, Right));
    }

    [Fact]
    public void Intersection_FullHeightSide_ReturnsBothEndpoints()
    {
        var points = RectangleAnalyzer.GetIntersectionPoints(
            Left, Right);

        Assert.Equal(2, points.Count);

        Assert.Contains(
            new Point(0, int.MinValue), points);

        Assert.Contains(
            new Point(0, int.MaxValue), points);
    }

    [Fact]
    public void Adjacency_FullHeightSide_IsProper()
    {
        Assert.Equal(
            AdjacencyType.Proper,
            RectangleAnalyzer.GetAdjacency(Left, Right));
    }

    [Fact]
    public void Adjacency_LargeGap_ReturnsNone()
    {
        var low = new Rectangle(
            new Point(-1, int.MinValue),
            new Point(0, int.MinValue + 1));

        var high = new Rectangle(
            new Point(0, int.MaxValue - 1),
            new Point(1, int.MaxValue));

        Assert.Equal(
            AdjacencyType.None,
            RectangleAnalyzer.GetAdjacency(low, high));
    }
}
