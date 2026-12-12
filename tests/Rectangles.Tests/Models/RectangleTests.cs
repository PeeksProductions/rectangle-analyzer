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
}