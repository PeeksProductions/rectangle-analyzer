namespace Rectangles.Core.Models;

// Either diagonal defines the same rectangle. The constructor puts the
// smaller X on the left and the smaller Y at the bottom.
//
//             Left = 2        Right = 10
//                 |               |
//     Top = 8     +---------------+  (10, 8)
//                 |               |
//                 |               |  Height = 6
//     Bottom = 2  +---------------+
//              (2, 2)   Width = 8
public sealed class Rectangle
{
    public int Left { get; }
    public int Right { get; }
    public int Top { get; }
    public int Bottom { get; }

    // Cast before subtracting. The distance from int.MinValue to
    // int.MaxValue is 4,294,967,295, which exceeds int.MaxValue.
    public long Width => (long) Right - Left;
    public long Height => (long) Top - Bottom;

    /// <summary>
    /// Creates an axis-aligned rectangle from two opposite corners in either order.
    /// </summary>
    /// <param name="firstCorner">Any corner of the rectangle.</param>
    /// <param name="secondCorner">The corner diagonally opposite <paramref name="firstCorner"/>.</param>
    /// <exception cref="ArgumentException">
    /// The corners have the same X or Y coordinate, giving the rectangle zero width or height.
    /// </exception>
    public Rectangle(Point firstCorner, Point secondCorner)
    {
        // Both dimensions must be positive. These inputs collapse to a
        // line or a single point.
        //
        //     Equal X       Equal Y       Both equal
        //        *
        //        |          *-----*           *
        //        *
        if (firstCorner.X == secondCorner.X)
        {
            throw new ArgumentException(
                "A rectangle must have a positive width.");
        }

        if (firstCorner.Y == secondCorner.Y)
        {
            throw new ArgumentException(
                "A rectangle must have a positive height.");
        }

        Left = Math.Min(firstCorner.X, secondCorner.X);
        Right = Math.Max(firstCorner.X, secondCorner.X);

        Bottom = Math.Min(firstCorner.Y, secondCorner.Y);
        Top = Math.Max(firstCorner.Y, secondCorner.Y);
    }
}
