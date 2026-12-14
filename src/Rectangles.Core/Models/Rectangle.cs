namespace Rectangles.Core.Models;

/* Two Opposite Corners Implementation.
 We only need two Cartesian points.

Eg.

   Y
   ↑
10 │
9  │
8  │      ┌───────────────────────┐ (10,8)
7  │      │                       │
6  │      │                       │
5  │      │                       │
4  │      │                       │
3  │      │                       │
2  │ (2,2)└───────────────────────┘
1  │
0  └────────────────────────────────────→ X
       1  2  3  4  5  6  7  8  9  10
    
    This simplifies the structure, however,
    it can introduce complications of points
    sharing an axis value.

eg. Where X's are equal.
        (2,8)
          │
          │
          │
          │
        (2,2)

eg. Where Y's are equal.
    (2,2) ───────────── (8,2)
*/
public sealed class Rectangle
{
    // We want only immutable rectangles so as not to complicate comparison
    public int Left { get; }
    public int Right { get; }
    public int Top { get; }
    public int Bottom { get; }

    // derived from boundaries.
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
        // These exceptions prohibit the creation of lines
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

        /* 
         * We use Longs because subtracting two valid ints
         * can produce an inordinately large value.
         *
         * Coordinate normalization.
         * Uniform Range between points regardless of order of arithmetic performed
         */
        Left = Math.Min(firstCorner.X, secondCorner.X);
        Right = Math.Max(firstCorner.X, secondCorner.X);

        Bottom = Math.Min(firstCorner.Y, secondCorner.Y);
        Top = Math.Max(firstCorner.Y, secondCorner.Y);
    }
}
