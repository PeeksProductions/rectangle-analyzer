using Rectangles.Core.Models;

namespace Rectangles.Tests.Models;

public class PointTests
{
    /*
    *       Input                 HashSet<Point>

            (2, 5) ────┐
            (2, 5) ────┴──────────► (2, 5)

            (8, 5) ────┐
            (8, 5) ────┴──────────► (8, 5)
    *
    *
    * Eliminate Duplicate Points. Useful for 'Intersection' checks.
    */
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