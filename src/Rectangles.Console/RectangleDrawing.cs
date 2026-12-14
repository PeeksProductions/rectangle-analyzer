using System.Globalization;
using System.Text;
using Rectangles.Core.Models;

/// <summary>
/// Draws a pair of rectangles on a bounded terminal grid. Nearby edges
/// may be spread apart for readability. Axis labels retain the input values.
/// </summary>
internal static class RectangleDrawing
{
    private const int MaxColumnIndex = 52;
    private const int MaxRowIndex = 12;

    public static void Write(Rectangle a, Rectangle b, IReadOnlySet<Point> points)
    {
        string drawing = Render(a, b, points);
        bool unicode = Console.OutputEncoding.CodePage == Encoding.UTF8.CodePage;
        bool useColor = !Console.IsOutputRedirected &&
                        Environment.GetEnvironmentVariable("NO_COLOR") is null &&
                        Environment.GetEnvironmentVariable("TERM") != "dumb";

        if (useColor)
            WriteColored(drawing, unicode);
        else
            Console.WriteLine(unicode ? drawing : new string(drawing.Select(ToAscii).ToArray()));
    }

    private static void WriteColored(string drawing, bool unicode)
    {
        var original = Console.ForegroundColor;
        var current = original;

        try
        {
            foreach (char character in drawing)
            {
                // Choose the color first. In ASCII both rectangles use '+' for corners.
                var color = GetCharacterColor(character, original);
                if (color != current)
                {
                    SetColor(color);
                    current = color;
                }
                Console.Write(unicode ? character : ToAscii(character));
            }
        }
        finally
        {
            SetColor(original);
        }
        Console.WriteLine();
    }

    private static void SetColor(ConsoleColor color)
    {
        // Some terminals report a negative value for the default color.
        if ((int)color < 0)
            Console.ResetColor();
        else
            Console.ForegroundColor = color;
    }

    private static ConsoleColor GetCharacterColor(char character, ConsoleColor defaultColor) =>
        character switch
        {
            'A' or '─' or '│' or '┌' or '┐' or '└' or '┘' => ConsoleColor.Cyan,
            'B' or '┄' or '┆' or '┏' or '┓' or '┗' or '┛' => ConsoleColor.Yellow,
            '●' or '═' or '║' => ConsoleColor.Magenta,
            _ => defaultColor
        };

    private static char ToAscii(char character) => character switch
    {
        '┌' or '┐' or '└' or '┘' or '┏' or '┓' or '┗' or '┛' => '+',
        '─' => '-',
        '│' => '|',
        '┄' => '=',
        '┆' => ':',
        '═' or '║' => '#',
        '●' => '*',
        _ => character
    };

    private static string Render(Rectangle a, Rectangle b, IReadOnlySet<Point> points)
    {
        int[] xCoordinates = [a.Left, a.Right, b.Left, b.Right];
        int[] yCoordinates = [a.Bottom, a.Top, b.Bottom, b.Top];
        double scale = CalculateScale(xCoordinates, yCoordinates);
        int maxXLabelWidth = xCoordinates.Max(value => FormatTick(value).Length);

        // Leave room for "A=B" between the sides and for one interior row.
        // Long X labels may require more space to keep adjacent ticks legible.
        var columns = MapAxis(xCoordinates, scale * 2, MaxColumnIndex, Math.Max(4, maxXLabelWidth + 1));
        var rows = MapAxis(yCoordinates, scale, MaxRowIndex, minimumSpacing: 2);
        var grid = CreateGrid(columns.Values.Max(), rows.Values.Max());

        var first = ProjectRectangle(a, columns, rows);
        var second = ProjectRectangle(b, columns, rows);
        Outline(grid, first, dashed: false);
        Outline(grid, second, dashed: true);
        DrawIntersectionPoints(grid, points, columns, rows);
        LabelRectangles(grid, first, second);

        return FormatGrid(grid, columns, rows, maxXLabelWidth);
    }

    private static double CalculateScale(int[] xCoordinates, int[] yCoordinates)
    {
        // Cast before subtracting. Even two tiny rectangles can be
        // 4,294,967,295 units apart from the leftmost to the rightmost edge.
        long width = (long)xCoordinates.Max() - xCoordinates.Min();
        long height = (long)yCoordinates.Max() - yCoordinates.Min();

        // A terminal cell is roughly twice as tall as it is wide. One unit
        // therefore uses twice as many columns as rows. The smaller scale
        // fits both rectangles, with extra spacing for close edges in MapAxis.
        return Math.Min(MaxColumnIndex / (2.0 * width), MaxRowIndex / (double)height);
    }

    private static Dictionary<int, int> MapAxis(
        int[] coordinates, double scale, int maxIndex, int minimumSpacing)
    {
        // Both rectangles use the same mapping. Equal edges stay together,
        // and distinct edges stay apart even when rounding would merge them.
        //
        // A one-unit gap with a minimum tick spacing of 12 columns
        //   X value      int.MinValue     0     1     int.MaxValue
        //   Rounded           0          26    26          52
        //   Displayed         0          26    38          52
        int[] edges = coordinates.Distinct().Order().ToArray();
        var positions = new Dictionary<int, int> { [edges[0]] = 0 };
        for (int i = 1; i < edges.Length; i++)
        {
            int scaledPosition = (int)Math.Round(((long)edges[i] - edges[0]) * scale);

            // Reserve a gap for every edge still to come so an early tick
            // near the right or top border cannot crowd out the last one.
            int remaining = edges.Length - 1 - i;
            int minimum = positions[edges[i - 1]] + minimumSpacing;
            int maximum = maxIndex - remaining * minimumSpacing;
            positions[edges[i]] = Math.Clamp(scaledPosition, minimum, maximum);
        }
        return positions;
    }

    private static char[][] CreateGrid(int right, int top)
    {
        // Both endpoints need a cell, including the origin at (0, 0).
        var grid = new char[top + 1][];
        for (int y = 0; y <= top; y++)
            grid[y] = new string(' ', right + 1).ToCharArray();
        return grid;
    }

    // Project the original corners onto the grid shared by both rectangles.
    // For the README example, the origin is (0, 0) and the scale is 2 rows per unit.
    //
    //     Coordinate     Grid (column, row)
    //       (0, 0)           (0, 0)
    //       (8, 6)          (32, 12)
    private static Rectangle ProjectRectangle(
        Rectangle rectangle, Dictionary<int, int> columns, Dictionary<int, int> rows) =>
        new(new Point(columns[rectangle.Left], rows[rectangle.Bottom]),
            new Point(columns[rectangle.Right], rows[rectangle.Top]));

    private static void Outline(char[][] grid, Rectangle rectangle, bool dashed)
    {
        // Double lines mark shared boundaries, including containment.
        // DrawIntersectionPoints replaces crossings and segment ends with dots.
        char horizontal = dashed ? '┄' : '─';
        char vertical = dashed ? '┆' : '│';
        foreach (int y in new[] { rectangle.Bottom, rectangle.Top })
        {
            for (int x = rectangle.Left + 1; x < rectangle.Right; x++)
                grid[y][x] = grid[y][x] == ' ' ? horizontal : '═';
        }
        foreach (int x in new[] { rectangle.Left, rectangle.Right })
        {
            for (int y = rectangle.Bottom + 1; y < rectangle.Top; y++)
                grid[y][x] = grid[y][x] == ' ' ? vertical : '║';
        }

        grid[rectangle.Top][rectangle.Left] = dashed ? '┏' : '┌';
        grid[rectangle.Top][rectangle.Right] = dashed ? '┓' : '┐';
        grid[rectangle.Bottom][rectangle.Left] = dashed ? '┗' : '└';
        grid[rectangle.Bottom][rectangle.Right] = dashed ? '┛' : '┘';
    }

    private static void DrawIntersectionPoints(
        char[][] grid, IReadOnlySet<Point> points, Dictionary<int, int> columns, Dictionary<int, int> rows)
    {
        // Each intersection combines the X of a vertical edge with the Y
        // of a horizontal edge. Reusing the maps keeps dots on the outlines.
        foreach (var point in points)
            grid[rows[point.Y]][columns[point.X]] = '●';
    }

    private static void LabelRectangles(char[][] grid, Rectangle first, Rectangle second)
    {
        if (first.Left == second.Left && first.Right == second.Right &&
            first.Bottom == second.Bottom && first.Top == second.Top)
        {
            int centerX = (first.Left + first.Right) / 2;
            int centerY = (first.Bottom + first.Top) / 2;
            "A=B".CopyTo(0, grid[centerY], centerX - 1, 3);
            return;
        }

        Label(grid, first, second, 'A');
        Label(grid, second, first, 'B');
    }

    private static void Label(char[][] grid, Rectangle rectangle, Rectangle other, char name)
    {
        int x = (rectangle.Left + rectangle.Right) / 2;
        int y = (rectangle.Bottom + rectangle.Top) / 2;

        // If the other rectangle covers the center, use an exposed strip.
        // A fully contained rectangle keeps its label in the center.
        //
        //     Both centered         Outer label moved
        //     +-------------+       +-------------+
        //     |     +-----+ |       |     +-----+ |
        //     |     |A B  | |       |  A  |  B  | |
        //     |     +-----+ |       |     +-----+ |
        //     +-------------+       +-------------+
        if (x >= other.Left && x <= other.Right && y >= other.Bottom && y <= other.Top)
        {
            if (rectangle.Left < other.Left) x = (rectangle.Left + other.Left) / 2;
            else if (rectangle.Right > other.Right) x = (rectangle.Right + other.Right) / 2;
            else if (rectangle.Bottom < other.Bottom) y = (rectangle.Bottom + other.Bottom) / 2;
            else if (rectangle.Top > other.Top) y = (rectangle.Top + other.Top) / 2;
        }

        grid[y][x] = name;
    }

    private static string FormatTick(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string FormatGrid(
        char[][] grid, Dictionary<int, int> columns, Dictionary<int, int> rows, int maxXLabelWidth)
    {
        var yLabels = rows.ToDictionary(pair => pair.Value, pair => FormatTick(pair.Key));
        int maxYLabelWidth = yLabels.Values.Max(label => label.Length);
        int margin = Math.Max(maxYLabelWidth + 4, maxXLabelWidth / 2 + 2);
        var output = new StringBuilder();
        output.AppendLine("  A ───   B ┄┄┄   ═ shared edge   ● boundary point");
        output.AppendLine();

        // Y increases upward in the model. Print the highest row first.
        for (int y = grid.Length - 1; y >= 0; y--)
        {
            string tick = yLabels.GetValueOrDefault(y, "");
            output.Append(tick.PadLeft(margin - 2)).Append("  ");
            output.AppendLine(new string(grid[y]).TrimEnd());
        }

        // Center each X coordinate below the column that represents it.
        var ticks = new string(' ', margin + grid[0].Length + maxXLabelWidth).ToCharArray();
        foreach (var (value, column) in columns)
        {
            string tick = FormatTick(value);
            tick.CopyTo(0, ticks, margin + column - tick.Length / 2, tick.Length);
        }
        return output.Append(new string(ticks).TrimEnd()).ToString();
    }
}
