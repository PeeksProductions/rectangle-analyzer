using System.Text;
using Rectangles.Core.Models;

/// <summary>
/// Draws a pair of rectangles on a bounded terminal grid. Nearby edges
/// may be spread apart for readability. Axis labels retain the input values.
/// </summary>
internal static class RectangleDrawing
{
    // These are the largest grid indices. The first row and column are zero.
    private const int MaxColumns = 52;
    private const int MaxRows = 12;

    public static void Write(Rectangle a, Rectangle b, IReadOnlySet<Point> points)
    {
        var drawing = Render(a, b, points);
        bool unicode = Console.OutputEncoding.CodePage == Encoding.UTF8.CodePage;
        if (Console.IsOutputRedirected || Environment.GetEnvironmentVariable("NO_COLOR") != null ||
            Environment.GetEnvironmentVariable("TERM") == "dumb")
        {
            Console.WriteLine(unicode ? drawing : new string(drawing.Select(Ascii).ToArray()));
            return;
        }

        // Some terminals report a negative value for the default color.
        // Resetting restores that default without assigning an invalid color.
        var original = Console.ForegroundColor;
        void SetColor(ConsoleColor color)
        {
            if ((int)color < 0) Console.ResetColor();
            else Console.ForegroundColor = color;
        }

        try
        {
            var current = original;
            foreach (char c in drawing)
            {
                var color = c switch
                {
                    'A' or '─' or '│' or '┌' or '┐' or '└' or '┘' => ConsoleColor.Cyan,
                    'B' or '┄' or '┆' or '┏' or '┓' or '┗' or '┛' => ConsoleColor.Yellow,
                    '●' or '═' or '║' => ConsoleColor.Magenta,
                    _ => original
                };
                if (color != current)
                {
                    SetColor(color);
                    current = color;
                }
                Console.Write(unicode ? c : Ascii(c));
            }
        }
        finally
        {
            SetColor(original);
        }
        Console.WriteLine();
    }

    private static char Ascii(char c) => c switch
    {
        '┌' or '┐' or '└' or '┘' or '┏' or '┓' or '┗' or '┛' => '+',
        '─' => '-',
        '│' => '|',
        '┄' => '=',
        '┆' => ':',
        '═' or '║' => '#',
        '●' => '*',
        _ => c
    };

    private static string Render(Rectangle a, Rectangle b, IReadOnlySet<Point> points)
    {
        int[] xs = [a.Left, a.Right, b.Left, b.Right];
        int[] ys = [a.Bottom, a.Top, b.Bottom, b.Top];
        // Cast before subtracting. Two valid int coordinates can be
        // 4,294,967,295 units apart, even if both rectangles are tiny.
        long width = (long)xs.Max() - xs.Min();
        long height = (long)ys.Max() - ys.Min();

        // A typical cell is twice as tall as it is wide. Allow two columns
        // per row and use the tighter of the horizontal and vertical limits.
        double scale = Math.Min(MaxColumns / (2.0 * width), MaxRows / (double)height);

        int xDigits = xs.Max(x => x.ToString().Length);
        int yDigits = ys.Max(y => y.ToString().Length);
        // Leave room for "A=B" between the sides and for one interior row.
        // Long X labels may require more space to keep adjacent ticks legible.
        var columns = MapAxis(xs, scale * 2, MaxColumns, Math.Max(4, xDigits + 1));
        var rows = MapAxis(ys, scale, MaxRows, 2);

        // Keep Y increasing upward until the rows are printed, top first.
        int right = columns.Values.Max();
        int top = rows.Values.Max();
        var grid = new char[top + 1][];
        for (int y = 0; y <= top; y++)
            grid[y] = new string(' ', right + 1).ToCharArray();

        Rectangle Project(Rectangle r) => new(
            new Point(columns[r.Left], rows[r.Bottom]),
            new Point(columns[r.Right], rows[r.Top]));

        var first = Project(a);
        var second = Project(b);
        Outline(grid, first, dashed: false);
        Outline(grid, second, dashed: true);

        // Every intersection combines an X edge and a Y edge from the input.
        // Reuse their mapped positions so dots stay on the outlines.
        foreach (var p in points)
            grid[rows[p.Y]][columns[p.X]] = '●';

        if (a.Left == b.Left && a.Right == b.Right && a.Bottom == b.Bottom && a.Top == b.Top)
        {
            "A=B".CopyTo(0, grid[top / 2], right / 2 - 1, 3);
        }
        else
        {
            Label(grid, first, second, 'A');
            Label(grid, second, first, 'B');
        }

        var output = new StringBuilder();
        output.AppendLine("  A ───   B ┄┄┄   ═ shared edge   ● boundary point");
        output.AppendLine();

        var yLabels = rows.ToDictionary(pair => pair.Value, pair => pair.Key.ToString());
        int margin = Math.Max(yDigits + 4, xDigits / 2 + 2);
        for (int y = top; y >= 0; y--)
        {
            string tick = yLabels.GetValueOrDefault(y, "");
            output.Append(tick.PadLeft(margin - 2)).Append("  ");
            output.AppendLine(new string(grid[y]).TrimEnd());
        }

        // Center each coordinate below the column that represents it.
        var ticks = new string(' ', margin + right + xDigits + 1).ToCharArray();
        foreach (var (value, column) in columns)
        {
            string tick = value.ToString();
            tick.CopyTo(0, ticks, margin + column - tick.Length / 2, tick.Length);
        }
        return output.Append(new string(ticks).TrimEnd()).ToString();
    }

    private static Dictionary<int, int> MapAxis(int[] values, double scale, int limit, int gap)
    {
        // Both rectangles use the same mapping. Equal edges stay together,
        // and distinct edges stay apart even when rounding would merge them.
        //
        // A one-unit gap with a minimum tick spacing of 12 columns
        //   X value      int.MinValue     0     1     int.MaxValue
        //   Rounded           0          26    26          52
        //   Displayed         0          26    38          52
        int[] edges = values.Distinct().Order().ToArray();
        var positions = new Dictionary<int, int> { [edges[0]] = 0 };
        for (int i = 1; i < edges.Length; i++)
        {
            int ideal = (int)Math.Round(((long)edges[i] - edges[0]) * scale);
            // Reserve a gap for every edge still to come. Otherwise an early
            // tick near the right or top border could crowd out the last one.
            int remaining = edges.Length - 1 - i;
            int minimum = positions[edges[i - 1]] + gap;
            positions[edges[i]] = Math.Clamp(ideal, minimum, limit - remaining * gap);
        }
        return positions;
    }

    private static void Outline(char[][] grid, Rectangle r, bool dashed)
    {
        // Double lines mark shared boundaries, including containment.
        // Render replaces isolated crossings and segment ends with dots.
        foreach (int y in new[] { r.Bottom, r.Top })
        {
            for (int x = r.Left + 1; x < r.Right; x++)
                grid[y][x] = grid[y][x] == ' ' ? (dashed ? '┄' : '─') : '═';
        }
        foreach (int x in new[] { r.Left, r.Right })
        {
            for (int y = r.Bottom + 1; y < r.Top; y++)
                grid[y][x] = grid[y][x] == ' ' ? (dashed ? '┆' : '│') : '║';
        }

        grid[r.Top][r.Left] = dashed ? '┏' : '┌';
        grid[r.Top][r.Right] = dashed ? '┓' : '┐';
        grid[r.Bottom][r.Left] = dashed ? '┗' : '└';
        grid[r.Bottom][r.Right] = dashed ? '┛' : '┘';
    }

    private static void Label(char[][] grid, Rectangle r, Rectangle other, char name)
    {
        int x = (r.Left + r.Right) / 2;
        int y = (r.Bottom + r.Top) / 2;

        // If the center falls in the other rectangle, use an exposed strip.
        // For a fully contained rectangle the center is already clear.
        if (x >= other.Left && x <= other.Right && y >= other.Bottom && y <= other.Top)
        {
            if (r.Left < other.Left) x = (r.Left + other.Left) / 2;
            else if (r.Right > other.Right) x = (r.Right + other.Right) / 2;
            else if (r.Bottom < other.Bottom) y = (r.Bottom + other.Bottom) / 2;
            else if (r.Top > other.Top) y = (r.Top + other.Top) / 2;
        }

        grid[y][x] = name;
    }
}
