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
}