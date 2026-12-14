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

        AddCrossings(firstRectangle, secondRectangle, points);
        AddCrossings(secondRectangle, firstRectangle, points);

        return points;
    }

    private static void AddCrossings(
        Rectangle verticalRectangle,
        Rectangle horizontalRectangle,
        HashSet<Point> points)
    {
        // Extract the vertical edges
        int[] xs = [verticalRectangle.Left, verticalRectangle.Right];
        
        // Extract the horizontal edges
        int[] ys = [horizontalRectangle.Bottom, horizontalRectangle.Top];

        // Generate the candidate coordinates.
        foreach (int x in xs)
        {
            /* 
             * This may appear to be quadratic [ O(n²) ] complexity at a glance
             * but in practice, it is constant [ O(1) ]
             * 
             * Each rectangle always has:
             *   two vertical edges and two horizontal edges.
             * Each pass evaluates exactly four candidate points.
             *
             * 
             */
            foreach (int y in ys)
            {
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

        // Matching vertical sides share a Y interval
        if (firstRectangle.Right == secondRectangle.Left ||
            firstRectangle.Left == secondRectangle.Right)
        {
            return ClassifyAdjacencyOverlap(
                firstRectangle.Bottom,
                firstRectangle.Top,
                secondRectangle.Bottom,
                secondRectangle.Top);
        }

        // Matching horizontal sides share an X interval
        if (firstRectangle.Top == secondRectangle.Bottom ||
            firstRectangle.Bottom == secondRectangle.Top)
        {
            return ClassifyAdjacencyOverlap(
                firstRectangle.Left,
                firstRectangle.Right,
                secondRectangle.Left,
                secondRectangle.Right);
        }

        // No opposing sides coincide
        return AdjacencyType.None;
    }

    private static AdjacencyType ClassifyAdjacencyOverlap(
        int aStart,
        int aEnd,
        int bStart,
        int bEnd)
    {
        // Determine the overlap
        int start = Math.Max(aStart, bStart);
        int end = Math.Min(aEnd, bEnd);

        // Eliminate invalid adjacency. 
        if (start >= end)
            return AdjacencyType.None;

        /* Determine whether complete sides are covered. Eg.,
         *      A       = [0, 6]
         *      B       = [2, 5]
         *      Overlap = [2, 5]
         */
        bool coversA = start == aStart && end == aEnd;
        bool coversB = start == bStart && end == bEnd;

        /* Cont. Prev. Example.
         *      coversA = false;
         *      coversB = true;
         */

         /*
         *  | coversA | coversB | Classification |

            | True    | True    | Proper  |
            | True    | False   | SubLine |
            | False   | True    | SubLine |
            | False   | False   | Partial |
         *
         */

        if (coversA && coversB)
            return AdjacencyType.Proper;

        if (coversA || coversB)
            return AdjacencyType.SubLine;

        return AdjacencyType.Partial;
    }
}
