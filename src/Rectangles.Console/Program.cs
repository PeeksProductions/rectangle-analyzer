using Rectangles.Core.Models;
using Rectangles.Core.Services;
using System.Globalization;
using System.Text;

const string usage = """
    Run without arguments for examples, or supply eight integers.
    Each group of four gives two opposite corners of one rectangle.
    Order    Ax1 Ay1 Ax2 Ay2 Bx1 By1 Bx2 By2
    Example  0 0 8 6 8 2 11 5
    Drawing  Add --graph or --draw to show each pair in the terminal.
    Example  --draw 0 0 8 6 8 2 11 5
    Help     --help or -h
    """;

// Strip the drawing flags first. Negative coordinates stay in the input.
//
// No coordinates     -> run the ten examples
// Eight coordinates  -> analyze a custom pair
// --graph or --draw  -> draw either mode
// --help or -h       -> print usage
// Invalid input      -> write to stderr and exit with code 1
var input = args.Where(arg => arg is not ("--graph" or "--draw")).ToArray();
bool showDrawing = input.Length != args.Length;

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

// Match the input parser so a printed negative coordinate can be reused
// even on systems that normally display a different minus sign.
static string FormatPoint(int x, int y) => FormattableString.Invariant($"({x}, {y})");

static string FormatBounds(Rectangle rectangle) =>
    $"{FormatPoint(rectangle.Left, rectangle.Bottom)} to {FormatPoint(rectangle.Right, rectangle.Top)}";

void ShowAnalysis(
    string title,
    Rectangle a,
    Rectangle b)
{
    // The text and the drawing use the same points, computed before scaling.
    var points = RectangleAnalyzer.GetIntersectionPoints(a, b);

    // A set has no guaranteed order. Sort for reproducible console output.
    var formattedPoints = points
        .OrderBy(p => p.X)
        .ThenBy(p => p.Y)
        .Select(point => FormatPoint(point.X, point.Y));

    string coordinates = points.Count == 0
        ? "None"
        : string.Join(", ", formattedPoints);

    // Keep the example titles readable on terminals with the ASCII drawing fallback.
    Console.WriteLine(Console.OutputEncoding.CodePage == Encoding.UTF8.CodePage
        ? title
        : title.Replace('—', '-'));
    Console.WriteLine($"  A                {FormatBounds(a)}");
    Console.WriteLine($"  B                {FormatBounds(b)}");
    Console.WriteLine($"  A contains B     {RectangleAnalyzer.Contains(a, b)}");
    Console.WriteLine($"  B contains A     {RectangleAnalyzer.Contains(b, a)}");
    Console.WriteLine($"  Boundary points  {coordinates}");
    Console.WriteLine($"  Adjacency        {RectangleAnalyzer.GetAdjacency(a, b)}");

    if (showDrawing)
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

    ShowAnalysis("Intersection — Two crossings",
        a, MakeRectangle(4, 2, 11, 8));

    ShowAnalysis("Intersection — Four crossings",
        a, MakeRectangle(3, -2, 5, 8));

    ShowAnalysis("Strict containment",
        a, MakeRectangle(2, 1, 6, 5));

    ShowAnalysis("Containment — Two shared edges",
        a, MakeRectangle(0, 0, 4, 3));

    ShowAnalysis("Proper adjacency",
        a, MakeRectangle(8, 0, 11, 6));

    ShowAnalysis("Sub-line adjacency",
        a, MakeRectangle(8, 2, 11, 5));

    ShowAnalysis("Partial adjacency",
        a, MakeRectangle(5, 6, 11, 9));

    ShowAnalysis("Corner contact — No adjacency",
        a, MakeRectangle(8, 6, 11, 9));

    ShowAnalysis("Disjoint rectangles",
        a, MakeRectangle(10, 1, 12, 5));

    ShowAnalysis("Identical rectangles — Mutual containment",
        a, MakeRectangle(0, 0, 8, 6));
}
