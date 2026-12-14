using Rectangles.Core.Enums;
using Rectangles.Core.Models;
using Rectangles.Core.Services;

namespace Rectangles.Tests.Services;

public class AdjacencyTests
{
    // A's right side runs from Y = 0 to 6. B starts at X = 8.
    // Read the first three rows as vertical sides laid out on a number line.
    //
    //       Y   0   2   4 5 6     9
    //       A   |-----------|
    //       B   |-----------|          Proper
    //       B       |-----|            SubLine
    //       B           |---------|    Partial
    //
    // Swapping the two rectangles must preserve the classification.
    [Theory]
    [InlineData(8, 0, 11, 6, AdjacencyType.Proper)]
    [InlineData(8, 2, 11, 5, AdjacencyType.SubLine)]
    [InlineData(8, 4, 11, 9, AdjacencyType.Partial)]

    // Horizontal adjacency
    [InlineData(0, 6, 8, 9, AdjacencyType.Proper)] // Complete horizontal side
    [InlineData(2, 6, 8, 9, AdjacencyType.SubLine)] // Shorter horizontal side
    [InlineData(5, 6, 11, 9, AdjacencyType.Partial)] // Overlap from X = 5 to 8

    // Additional vertical scenarios
    [InlineData(8, -2, 11, 8, AdjacencyType.SubLine)] // B has the longer side
    [InlineData(8, -2, 11, 4, AdjacencyType.Partial)] // Equal-length, offset sides

    // No adjacency
    [InlineData(8, 6, 11, 9, AdjacencyType.None)] // One point at (8, 6)
    [InlineData(8, 7, 11, 9, AdjacencyType.None)] // Gap along Y
    [InlineData(9, 0, 12, 6, AdjacencyType.None)] // Gap along X
    [InlineData(4, 2, 11, 8, AdjacencyType.None)] // Overlapping interiors
    [InlineData(0, 2, 6, 5, AdjacencyType.None)] // Containment with shared boundary
    [InlineData(0, 0, 8, 6, AdjacencyType.None)] // Identical rectangles

    // Moving B down one unit from corner contact creates a shared segment.
    [InlineData(8, 5, 11, 8, AdjacencyType.Partial)]
    public void GetAdjacency_ClassifiesBothOrders(
        int x1,
        int y1,
        int x2,
        int y2,
        AdjacencyType expected)
    {
        var a = new Rectangle(
            new Point(0, 0),
            new Point(8, 6));

        var b = new Rectangle(
            new Point(x1, y1),
            new Point(x2, y2));

        Assert.Equal(
            expected,
            RectangleAnalyzer.GetAdjacency(a, b));

        Assert.Equal(
            expected,
            RectangleAnalyzer.GetAdjacency(b, a));
    }
}
