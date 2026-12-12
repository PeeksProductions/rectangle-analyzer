using Rectangles.Core.Models;
using Rectangles.Core.Services;

namespace Rectangles.Tests.Services;

public class ContainmentTests
{
    [Fact]
    public void Contains_WhenOneRectangleIsInsideTheOther_IsDirectional()
    {
        var outerRectangle = new Rectangle(
            new Point(-4, -2),
            new Point(6, 5));

        var innerRectangle = new Rectangle(
            new Point(-1, 0),
            new Point(3, 4));

        Assert.True(RectangleAnalyzer.Contains(outerRectangle, innerRectangle));
        Assert.False(RectangleAnalyzer.Contains(innerRectangle, outerRectangle));
    }
}