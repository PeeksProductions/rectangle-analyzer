using Rectangles.Core.Models;
using Rectangles.Core.Services;

namespace Rectangles.Tests.Services;

public class ContainmentTests
{
    //   (-4, 5) +-------------------+ (6, 5)
    //           |       outer       |
    //           |     +-------+     |
    //           |     | inner |     |
    //           |     +-------+     |
    //  (-4, -2) +-------------------+ (6, -2)
    //
    // Reversing the arguments changes which rectangle must fit.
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

    [Theory]
    [InlineData(0, 2, 6, 5, true)]     // Shares the left boundary
    [InlineData(0, 0, 10, 8, true)]    // Identical bounds
    [InlineData(6, 5, 2, 2, true)]     // Reversed corners
    [InlineData(-1, 2, 6, 5, false)]   // Extends past the left
    [InlineData(2, 2, 11, 5, false)]   // Extends past the right
    [InlineData(2, -1, 6, 5, false)]   // Extends below
    [InlineData(2, 2, 6, 9, false)]    // Extends above
    [InlineData(10, 2, 12, 5, false)]  // Touches from outside
    [InlineData(12, 2, 14, 5, false)]  // Completely separate
    public void Contains_ChecksAllFourBoundaries(
        int x1,
        int y1,
        int x2,
        int y2,
        bool expected)
    {
        var outerRectangle = new Rectangle(
            new Point(0, 0),
            new Point(10, 8));

        var innerRectangle = new Rectangle(
            new Point(x1, y1),
            new Point(x2, y2));

        bool actual = RectangleAnalyzer.Contains(outerRectangle, innerRectangle);

        Assert.Equal(expected, actual);
    }
}
