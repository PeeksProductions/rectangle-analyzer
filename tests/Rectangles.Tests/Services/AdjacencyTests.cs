using Rectangles.Core.Enums;
using Rectangles.Core.Models;
using Rectangles.Core.Services;

namespace Rectangles.Tests.Services;

public class AdjacencyTests
{
    // GetAdjacency(A, B) == GetAdjacency(B, A)
    [Theory]
    [InlineData(8, 0, 11, 6, AdjacencyType.Proper)]
    [InlineData(8, 2, 11, 5, AdjacencyType.SubLine)]
    [InlineData(8, 4, 11, 9, AdjacencyType.Partial)]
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