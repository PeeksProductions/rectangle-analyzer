using Rectangles.Core.Models;

namespace Rectangles.Tests.Models;

public class RectangleTests
{
    /*
                  Y
                  ↑
       4    ┌─────┼──────────┐ (5,4)
            │     │          │
            │     │          │
       0 ───┼─────┼──────────┼───→ X
            │     │          │
      -2    └─────┼──────────┘
         (-3,-2)

    Width  = 5 - (-3) = 8
    Height = 4 - (-2) = 6
    */
    [Fact]
    public void Constructor_WhenRectangleCrossesOrigin_CalculatesDimensions()
    {
        // Arrange
        var firstPoint = new Point(-3, -2);
        var secondPoint = new Point(5, 4);

        // Act
        var rectangle = new Rectangle(firstPoint, secondPoint);

        // Assert
        Assert.Equal(8L, rectangle.Width);
        Assert.Equal(6L, rectangle.Height);
    }

    [Theory]
    [InlineData(2, 3, 10, 8)]
    [InlineData(10, 8, 2, 3)]
    [InlineData(2, 8, 10, 3)]
    [InlineData(10, 3, 2, 8)]
    public void Constructor_NormalizesOppositeCorners(
        int x1, int y1, int x2, int y2)
    {
        var firstPoint = new Point(x1, y1);
        var secondPoint = new Point(x2, y2);

        var rectangle = new Rectangle(firstPoint, secondPoint);

        Assert.Equal(2, rectangle.Left);
        Assert.Equal(10, rectangle.Right);
        Assert.Equal(3, rectangle.Bottom);
        Assert.Equal(8, rectangle.Top);
    }

    [Theory]
    [InlineData(2, 2, 2, 8)] // Zero width. Matching Y values.
    [InlineData(2, 2, 8, 2)] // Zero height. Matching X values.
    [InlineData(2, 2, 2, 2)] // Identical points. Matching everything.
    public void Constructor_WhenDimensionIsZero_ThrowsArgumentException(
        int x1, int y1, int x2, int y2)
    {
        var firstPoint = new Point(x1, y1);
        var secondPoint = new Point(x2, y2);

        // No need to check for exact text message.
        Assert.Throws<ArgumentException>(
            () => new Rectangle(firstPoint, secondPoint));
    }

    [Fact] // We ought to check for 'int' arithmetic before values are converted to Longs
    public void Constructor_WithExtremeCoordinates_AvoidsOverflow()
    {
        // int Min = -2,147,483,648; int Max = 2,147,483,647;
        var firstPoint = new Point(int.MinValue, int.MinValue);
        var secondPoint = new Point(int.MaxValue, int.MaxValue);

        var rectangle = new Rectangle(firstPoint, secondPoint);

        // int Max - int Min = 4,294,967,295;
        Assert.Equal(4_294_967_295L, rectangle.Width);
        Assert.Equal(4_294_967_295L, rectangle.Height);
    }
}