using Rectangles.Core.Models;

namespace Rectangles.Tests.Models;

public class PointTests
{
    // Two passes can find the same corner. Point compares by coordinates.
    // (2, 5) from A and (2, 5) from B give one entry in the set.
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
