using Rectangles.Core.Models;

namespace Rectangles.Tests.Models;

public class PointTests
{
    // Both passes find the same corner. Point compares by coordinates.
    //
    //     Pass 1  (2, 5) --+
    //                      +--> HashSet<Point> { (2, 5) }
    //     Pass 2  (2, 5) --+
    [Fact]
    public void EqualPoints_AppearOnlyOnceInHashSet()
    {
        var points = new HashSet<Point>
        {
            new Point(2, 5)
        };

        points.Add(new Point(2, 5));
        Assert.Single(points);
    }
}
