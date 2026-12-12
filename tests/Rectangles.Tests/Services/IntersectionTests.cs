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
        var b = new Rectangle(
            new Point(4, 2),
            new Point(11, 8));

        var points = RectangleAnalyzer.GetIntersectionPoints(A, b);

        Assert.Contains(new Point(8, 2), points);
        Assert.Contains(new Point(4, 6), points);
        Assert.Equal(2, points.Count);
    }

    // Reusable Helper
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

    /*
     * Check for Cross Shaped edge case.
              ┌───────┐
              │       │
    ┌─────────●───────●─────────┐
    │         │       │         │
    │         │       │         │
    └─────────●───────●─────────┘
              │       │
              └───────┘
     *
     * Neither rectangle contains a corner of the other rectangle, yet four intersection points exist.
     *
     */

    [Fact]
    public void CrossShape_ReturnsFourPoints()
    {
        AssertPoints(3, -2, 5, 8,
            new Point(3, 0),
            new Point(3, 6),
            new Point(5, 0),
            new Point(5, 6));
    }
}