using Rectangles.Core.Models;
using Rectangles.Core.Services;
using System.Globalization;

const string usage = """
    Run without arguments for examples, or supply eight integers.
    Each group of four gives two opposite corners of one rectangle.
    Order    Ax1 Ay1 Ax2 Ay2 Bx1 By1 Bx2 By2
    Example  0 0 8 6 8 2 11 5
    Drawing  Add --graph or --draw to show each pair in the terminal.
    Example  --draw 0 0 8 6 8 2 11 5
    Help     --help or -h
    """;

// Remove only the two drawing flags before counting coordinates. This lets
// either flag move around without treating negative numbers as options.
var input = args.Where(arg => arg is not ("--graph" or "--draw")).ToArray();
bool draw = input.Length != args.Length;

if (input.Length == 0)
{
    RunExamples();
    return 0;
}

if (input is ["--help"] or ["-h"])
{
    Console.WriteLine(usage);
    return 0;
}

if (input.Length != 8)
{
    Console.Error.WriteLine(usage);
    return 1;
}

var a = ParseRectangle("A", input[..4]);
var b = ParseRectangle("B", input[4..]);

if (a is null || b is null)
{
    return 1;
}

ShowAnalysis("Custom rectangles", a, b);
return 0;

static Rectangle? ParseRectangle(string name, string[] input)
{
    int[] values = new int[4];

    for (int i = 0; i < values.Length; i++)
    {
        if (!int.TryParse(input[i], CultureInfo.InvariantCulture, out values[i]))
        {
            Console.Error.WriteLine(
                $"Rectangle {name} requires a 32-bit integer at position {i + 1}.");
            return null;
        }
    }

    try
    {
        return MakeRectangle(values[0], values[1], values[2], values[3]);
    }
    catch (ArgumentException ex)
    {
        Console.Error.WriteLine($"Rectangle {name} - {ex.Message}");
        return null;
    }
}

// Convert the two input corners into the model used by the analyzer.
static Rectangle MakeRectangle(int x1, int y1, int x2, int y2)
{
    return new Rectangle(
        new Point(x1, y1),
        new Point(x2, y2));
}

void ShowAnalysis(
    string title,
    Rectangle a,
    Rectangle b)
{
    // The text and the drawing use the same points, computed before scaling.
    var points = RectangleAnalyzer.GetIntersectionPoints(a, b);

    // A set has no guaranteed order. Sort for reproducible console output.
    var ordered = points
        .OrderBy(p => p.X)
        .ThenBy(p => p.Y)
        .Select(p => $"({p.X}, {p.Y})");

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
    if (draw)
    {
        Console.WriteLine();
        RectangleDrawing.Write(a, b, points);
    }

    Console.WriteLine();
}

void RunExamples()
{
    // Keep A fixed in all ten examples so only B changes between drawings.
    // The README shows the same pairs with their boundary points marked.
    var a = MakeRectangle(0, 0, 8, 6);

    Console.WriteLine("Shared edges are represented by their endpoints.");
    Console.WriteLine();

    ShowAnalysis("Two crossings",
        a, MakeRectangle(4, 2, 11, 8));

    ShowAnalysis("Four crossings",
        a, MakeRectangle(3, -2, 5, 8));

    ShowAnalysis("Strict containment",
        a, MakeRectangle(2, 1, 6, 5));

    ShowAnalysis("Two shared edges",
        a, MakeRectangle(0, 0, 4, 3));

    ShowAnalysis("Proper adjacency",
        a, MakeRectangle(8, 0, 11, 6));

    ShowAnalysis("Sub-line adjacency",
        a, MakeRectangle(8, 2, 11, 5));

    ShowAnalysis("Partial adjacency",
        a, MakeRectangle(5, 6, 11, 9));

    ShowAnalysis("Corner contact",
        a, MakeRectangle(8, 6, 11, 9));

    ShowAnalysis("Separate rectangles",
        a, MakeRectangle(10, 1, 12, 5));

    ShowAnalysis("Identical rectangles",
        a, MakeRectangle(0, 0, 8, 6));
}
