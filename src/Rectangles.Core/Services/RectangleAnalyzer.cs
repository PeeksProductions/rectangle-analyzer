using Rectangles.Core.Models;
using Rectangles.Core.Enums;
namespace Rectangles.Core.Services;

public static class RectangleAnalyzer
{
    /// <summary>
    /// Determines whether the outer rectangle completely contains the inner
    /// rectangle, including shared boundaries.
    /// </summary>
    /// <param name="outerRectangle">The rectangle that may contain the other rectangle.</param>
    /// <param name="innerRectangle">The rectangle to test for containment.</param>
    /// <returns>
    /// <see langword="true"/> if every point of <paramref name="innerRectangle"/>
    /// lies inside or on the boundary of <paramref name="outerRectangle"/>,
    /// otherwise <see langword="false"/>. Identical rectangles contain each other.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Either rectangle is <see langword="null"/>.
    /// </exception>
    public static bool Contains(Rectangle outerRectangle, Rectangle innerRectangle)
    {
        ArgumentNullException.ThrowIfNull(outerRectangle);
        ArgumentNullException.ThrowIfNull(innerRectangle);

        // Check each axis separately. Equality at either end is allowed.
        //
        //     outer   [----------------]     [----------------]
        //     inner       [------------]          [--------------]
        //                    fits                    extends past
        //
        // Both the X and Y intervals must fit.
        bool fitsHorizontally =
            innerRectangle.Left >= outerRectangle.Left &&
            innerRectangle.Right <= outerRectangle.Right;

        bool fitsVertically =
            innerRectangle.Top <= outerRectangle.Top &&
            innerRectangle.Bottom >= outerRectangle.Bottom;

        return fitsHorizontally && fitsVertically;
    }

    /// <summary>
    /// Finds the unique intersection points of two axis-aligned rectangle boundaries.
    /// </summary>
    /// <param name="firstRectangle">The first rectangle to compare.</param>
    /// <param name="secondRectangle">The second rectangle to compare.</param>
    /// <returns>
    /// A set of distinct intersection points, or an empty set if the boundaries
    /// do not intersect.
    /// </returns>
    /// <remarks>
    /// Each shared line segment contributes its two endpoints. A shared corner
    /// appears only once. The order of the returned points is unspecified.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// Either rectangle is <see langword="null"/>.
    /// </exception>
    public static IReadOnlySet<Point> GetIntersectionPoints(
        Rectangle firstRectangle,
        Rectangle secondRectangle)
    {
        ArgumentNullException.ThrowIfNull(firstRectangle);
        ArgumentNullException.ThrowIfNull(secondRectangle);

        var points = new HashSet<Point>();

        // A = (0, 0) to (8, 6). B = (4, 2) to (11, 8).
        //
        //             +-------------+
        //             |      B      |
        //     +-------*-------+     |    (4, 6)  B vertical, A horizontal
        //     |       |       |     |
        //     |       +-------*-----+    (8, 2)  A vertical, B horizontal
        //     |   A           |
        //     +---------------+
        //
        // The first pass finds (8, 2). Swapping roles finds (4, 6).
        // Each end of a shared segment is a corner of at least one rectangle.
        // Its perpendicular edge finds that endpoint in one of these passes.
        AddCrossings(firstRectangle, secondRectangle, points);
        AddCrossings(secondRectangle, firstRectangle, points);

        return points;
    }

    private static void AddCrossings(
        Rectangle verticalRectangle,
        Rectangle horizontalRectangle,
        HashSet<Point> points)
    {
        // Two X values and two Y values give four candidates per pass,
        // regardless of the rectangles' dimensions.
        int[] xs = [verticalRectangle.Left, verticalRectangle.Right];
        int[] ys = [horizontalRectangle.Bottom, horizontalRectangle.Top];

        foreach (int x in xs)
        {
            foreach (int y in ys)
            {
                // Keep only points that lie on both finite edges.
                if (x >= horizontalRectangle.Left &&
                    x <= horizontalRectangle.Right &&
                    y >= verticalRectangle.Bottom &&
                    y <= verticalRectangle.Top)
                {
                    points.Add(new Point(x, y));
                }
            }
        }
    }

    /// <summary>
    /// Classifies the adjacency relationship between two rectangles.
    /// </summary>
    /// <param name="firstRectangle">The first rectangle to compare.</param>
    /// <param name="secondRectangle">The second rectangle to compare.</param>
    /// <returns>
    /// <see cref="AdjacencyType.Proper"/> if the shared segment spans both complete sides,
    /// <see cref="AdjacencyType.SubLine"/> if it spans exactly one complete side,
    /// <see cref="AdjacencyType.Partial"/> if it spans only part of each side,
    /// or <see cref="AdjacencyType.None"/> if the rectangles are not adjacent.
    /// </returns>
    /// <remarks>
    /// Opposing sides must share a segment of positive length. Rectangles that
    /// touch only at a corner or have overlapping interiors are not adjacent.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// Either rectangle is <see langword="null"/>.
    /// </exception>
    public static AdjacencyType GetAdjacency(
        Rectangle firstRectangle,
        Rectangle secondRectangle)
    {
        ArgumentNullException.ThrowIfNull(firstRectangle);
        ArgumentNullException.ThrowIfNull(secondRectangle);

        // Opposing sides put the interiors on opposite sides of the line.
        // Matching two left sides, for example, could count containment.
        // The # marks show the part shared by A and B.
        //
        //     Vertical (compare Y)       Horizontal (compare X)
        //        +-------+                     +-------+
        //        |       #----+                |   B   |
        //        |   A   # B  |           +----####----+
        //        |       #----+           |   A   |
        //        +-------+                +-------+
        if (firstRectangle.Right == secondRectangle.Left ||
            firstRectangle.Left == secondRectangle.Right)
        {
            return ClassifyAdjacencyOverlap(
                firstRectangle.Bottom,
                firstRectangle.Top,
                secondRectangle.Bottom,
                secondRectangle.Top);
        }

        if (firstRectangle.Top == secondRectangle.Bottom ||
            firstRectangle.Bottom == secondRectangle.Top)
        {
            return ClassifyAdjacencyOverlap(
                firstRectangle.Left,
                firstRectangle.Right,
                secondRectangle.Left,
                secondRectangle.Right);
        }

        return AdjacencyType.None;
    }

    private static AdjacencyType ClassifyAdjacencyOverlap(
        int aStart,
        int aEnd,
        int bStart,
        int bEnd)
    {
        // A corner gives start == end. A gap gives start > end.
        // Direct comparisons avoid overflow when endpoints are far apart.
        int start = Math.Max(aStart, bStart);
        int end = Math.Min(aEnd, bEnd);

        if (start >= end)
            return AdjacencyType.None;

        // Compare the overlap with each complete side.
        //
        //              Proper          SubLine         Partial
        //     A       [--------]      [--------]      [--------]
        //     B       [--------]         [---]            [--------]
        //     shared  [--------]         [---]            [----]
        //
        // In the middle example, swapping A and B still gives SubLine.
        bool coversA = start == aStart && end == aEnd;
        bool coversB = start == bStart && end == bEnd;

        if (coversA && coversB)
            return AdjacencyType.Proper;

        if (coversA || coversB)
            return AdjacencyType.SubLine;

        return AdjacencyType.Partial;
    }
}
