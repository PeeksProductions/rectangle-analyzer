using Rectangles.Core.Models;
using Rectangles.Core.Services;

namespace Rectangles.Tests.Services;

public class IntersectionTests
{
    private static readonly Rectangle A =
        new(new Point(0, 0), new Point(8, 6));

    [Fact]
    public void OffsetRectangles_ReturnBothCrossings()
    {
        AssertPoints(4, 2, 11, 8,
            new Point(8, 2),
            new Point(4, 6));
    }

    private static void AssertPoints(
        int x1,
        int y1,
        int x2,
        int y2,
        params Point[] expected)
    {
        var b = new Rectangle(
            new Point(x1, y1),
            new Point(x2, y2));

        var actual = RectangleAnalyzer.GetIntersectionPoints(A, b);

        Assert.Equal(expected.Length, actual.Count);

        foreach (var point in expected)
        {
            Assert.Contains(point, actual);
        }

        // Reversing the rectangle arguments must produce the same set of intersection coordinates.
        var reversed = RectangleAnalyzer.GetIntersectionPoints(b, A);

        Assert.True(actual.SetEquals(reversed));
    }

    // rectangles with no boundary intersections
    [Theory]
    [InlineData(2, 1, 6, 5)]   // Strictly inside
    [InlineData(10, 1, 12, 5)] // Gap along X
    [InlineData(2, 7, 6, 9)]   // Gap along Y
    public void SeparateBoundaries_ReturnNoPoints(
        int x1,
        int y1,
        int x2,
        int y2)
    {
        AssertPoints(x1, y1, x2, y2);
    }

    // No corner lies inside the other rectangle, yet four edges cross.
    //
    //             +---+
    //             | B |
    //       +-----*---*-----+  Y = 6
    //       | A   |   |     |
    //       +-----*---*-----+  Y = 0
    //             |   |
    //             +---+
    //             3   5        X
    [Fact]
    public void CrossShape_ReturnsFourPoints()
    {
        AssertPoints(3, -2, 5, 8,
            new Point(3, 0),
            new Point(3, 6),
            new Point(5, 0),
            new Point(5, 6));
    }

    //               +-----+
    //               |  B  |
    //     +---------*-----+  (8, 6)
    //     |    A    |
    //     +---------+
    //
    // Both passes find the same corner. The result contains it once.
    [Fact]
    public void CornerTouch_ReturnsOnePoint()
    {
        AssertPoints(8, 6, 11, 9,
            new Point(8, 6));
    }

    // The same two endpoints occur when B touches A from either side.
    // The asterisks are (8, 5) and (8, 2). The # marks the shared line.
    //
    //       B outside A             B inside A
    //     +-----------+           +-----------+
    //     |           *-----+     |     +-----*
    //     |     A     #  B  |     |  A  |  B  #
    //     |           *-----+     |     +-----*
    //     +-----------+           +-----------+
    [Fact]
    public void SharedVerticalSide_ReturnsEndpoints()
    {
        AssertPoints(8, 2, 11, 5,
            new Point(8, 2),
            new Point(8, 5));
    }

    // The shared part of A's top side runs from (5, 6) to (8, 6).
    //
    //               +-----------+
    //               |     B     |
    //     +---------*#####*-----+
    //     |      A        |
    //     +---------------+
    [Fact]
    public void PartialHorizontalSide_ReturnsEndpoints()
    {
        AssertPoints(5, 6, 11, 9,
            new Point(5, 6),
            new Point(8, 6));
    }

    // B touches A's left side from the inside, from Y = 2 to 5.
    [Fact]
    public void ContainedWithSharedEdge_ReturnsEndpoints()
    {
        AssertPoints(0, 2, 6, 5,
            new Point(0, 2),
            new Point(0, 5));
    }

    // All four sides coincide. Each corner ends two shared segments.
    [Fact]
    public void IdenticalRectangles_ReturnFourDistinctCorners()
    {
        AssertPoints(0, 0, 8, 6,
            new Point(0, 0),
            new Point(0, 6),
            new Point(8, 0),
            new Point(8, 6));
    }

    // Two segments share (0, 0), leaving three distinct endpoints.
    //
    //             +---------------+
    //             |       A       |
    //      (0, 3) *-------+       |
    //             #   B   |       |
    //      (0, 0) *#######*-------+
    //                   (4, 0)
    [Fact]
    public void TwoSharedEdges_ReturnThreeDistinctEndpoints()
    {
        AssertPoints(0, 0, 4, 3,
            new Point(0, 0),
            new Point(4, 0),
            new Point(0, 3));
    }
}
