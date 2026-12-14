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

    /*
     * Check for Corner Touching edge case.
                  ┌───────────┐
                  │           │
                  │     B     │
    ┌─────────────●───────────┘
    │             │
    │      A      │
    └─────────────┘
     *
     * Both 'AddCrossing' passes will discover the same coordinate.
     *
     */
    [Fact]
    public void CornerTouch_ReturnsOnePoint()
    {
        // The HashSet<Point> should eliminate the duplicate point touching both.
        AssertPoints(8, 6, 11, 9,
            new Point(8, 6));
    }

    /*
     * Test #1 for "Shared Vertical Edges"
     *
     * eg. Vertical (8, 2) and (8, 5)
     */
    [Fact]
    public void SharedVerticalSide_ReturnsEndpoints()
    {
        AssertPoints(8, 2, 11, 5,
            new Point(8, 2),
            new Point(8, 5));
    }

    /*
     * Test #2 for "Shared Horizontal Edges"
     *
     * eg. Horizontal (5, 6) and (8, 6)
     */
    [Fact]
    public void PartialHorizontalSide_ReturnsEndpoints()
    {
        AssertPoints(5, 6, 11, 9,
            new Point(5, 6),
            new Point(8, 6));
    }

    /*
     * Test for "Shared Boundary" Containment.
     *
     * The ends of a shared segment occur where a perpendicular edge from at least
     *  one rectangle meets the other rectangle's boundary.
     */
    [Fact]
    public void ContainedWithSharedEdge_ReturnsEndpoints()
    {
        AssertPoints(0, 2, 6, 5,
            new Point(0, 2),
            new Point(0, 5));
    }

    /*
     * Test for "Identical Rectangles"
     *
     * Two identical rectangles share all four boundary points.
     */
    [Fact]
    public void IdenticalRectangles_ReturnFourDistinctCorners()
    {
        AssertPoints(0, 0, 8, 6,
            new Point(0, 0),
            new Point(0, 6),
            new Point(8, 0),
            new Point(8, 6));
    }

    /*
    * Tests to see if it can return exactly three distinct intersection points. 
    *
    * Eg.
    * Rectangle B is contained within rectangle A and shares two perpendicular boundary segments.
    *
    * (0,6) ┌──────────────────────┐
            │                      │
            │          A           │
      (0,3) ●───────────┐          │
            ║           │          │
            ║     B     │          │
      (0,0) ●═══════════●──────────┘
                 (4,0)       (8,0)
    *
    *
    */

    [Fact]
    public void TwoSharedEdges_ReturnThreeDistinctEndpoints()
    {
        AssertPoints(0, 0, 4, 3,
            new Point(0, 0),
            new Point(4, 0),
            new Point(0, 3));
    }
}