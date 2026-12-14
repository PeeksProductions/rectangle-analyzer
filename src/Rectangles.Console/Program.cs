using Rectangles.Core.Models;
using Rectangles.Core.Services;

var a = MakeRectangle(0, 0, 8, 6);
var b = MakeRectangle(4, 2, 11, 8);

ShowAnalysis("Two crossings", a, b);

// convenience function for constructing rectangles from console inputs only.
// Not used in the unit tests.
static Rectangle MakeRectangle(int x1, int y1, int x2, int y2)
{
    return new Rectangle(
        new Point(x1, y1),
        new Point(x2, y2));
}

// Present the results
static void ShowAnalysis(
    string title,
    Rectangle a,
    Rectangle b)
{
    var points = RectangleAnalyzer.GetIntersectionPoints(a, b);

    // Sort the intersection points with LINQ so that the output is consistent and easier to read.
    // A set 'IReadOnlySet<Point>' does not guarantee a particular enumeration order.
    var ordered = points
        .OrderBy(p => p.X)
        .ThenBy(p => p.Y)
        .Select(p => $"({p.X}, {p.Y})");

    // Handle an empty collection
    string coordinates = points.Count == 0
        ? "None"
        : string.Join(", ", ordered);

    Console.WriteLine(title);
    Console.WriteLine($"  A                ({a.Left}, {a.Bottom}) to ({a.Right}, {a.Top})");
    Console.WriteLine($"  B                ({b.Left}, {b.Bottom}) to ({b.Right}, {b.Top})");
    Console.WriteLine($"  A contains B     {RectangleAnalyzer.Contains(a, b)}");
    Console.WriteLine($"  B contains A     {RectangleAnalyzer.Contains(b, a)}");
    Console.WriteLine($"  Boundary points  {coordinates}");
    Console.WriteLine($"  Adjacency        {RectangleAnalyzer.GetAdjacency(a, b)}");
    Console.WriteLine();
}