using Rectangles.Core.Models;
using Rectangles.Core.Enums;
namespace Rectangles.Core.Services;

public static class RectangleAnalyzer
{
    /*
    * Determines whether the outer rectangle completely contains
    * the inner rectangle, including shared boundaries.
    */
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

    // Communicates uniqueness and provides a read-only API.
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
    public static AdjacencyType GetAdjacency(
        Rectangle firstRectangle,
        Rectangle secondRectangle)
    {
        ArgumentNullException.ThrowIfNull(firstRectangle);
        ArgumentNullException.ThrowIfNull(secondRectangle);

        // Vertical contingent Shared Edges Checked
        if (firstRectangle.Right == secondRectangle.Left ||
            firstRectangle.Left == secondRectangle.Right)
        {
            return ClassifyAdjacencyOverlap(
                firstRectangle.Bottom,
                firstRectangle.Top,
                secondRectangle.Bottom,
                secondRectangle.Top);
        }

        // Horizontal contingent Shared Edges Checked
        if (firstRectangle.Top == secondRectangle.Bottom ||
            firstRectangle.Bottom == secondRectangle.Top)
        {
            return ClassifyAdjacencyOverlap(
                firstRectangle.Left,
                firstRectangle.Right,
                secondRectangle.Left,
                secondRectangle.Right);
        }

        // No contingency means no adjacency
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

        // Eliminate invalid adjacency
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
