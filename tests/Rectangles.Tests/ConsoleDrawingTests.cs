using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Rectangles.Tests;

// Exercise the built console app, including flag parsing, without changing
// Console.Out or any other process-wide settings in the test runner.
public class ConsoleDrawingTests
{
    private static readonly string Legend = "boundary point" + Environment.NewLine;

    [Fact]
    public async Task NoFlag_KeepsAllTenExamplesTextOnly()
    {
        var result = await Run();
        Assert.Equal(0, result.ExitCode);
        Assert.Equal(10, result.Output.Split("Adjacency ").Length - 1);
        Assert.DoesNotContain(Legend, result.Output);
    }

    [Theory]
    [InlineData("--graph")]
    [InlineData("--draw")]
    public async Task FlagAlone_DrawsEveryExample(string flag)
    {
        var result = await Run(flag);
        Assert.Equal(0, result.ExitCode);
        Assert.Empty(result.Error);
        Assert.DoesNotContain("\u001b", result.Output, StringComparison.Ordinal);
        Assert.Equal(10, result.Output.Split(Legend).Length - 1);
        Assert.Contains("A=B", result.Output);
    }

    [Fact]
    public async Task CustomPair_BothFlagsAndArgumentOrdersGiveTheSameDrawing()
    {
        var first = await Run("--draw 0 0 8 6 8 2 11 5");
        var second = await Run("8 6 0 0 11 5 8 2 --graph");

        Assert.Equal(0, first.ExitCode);
        Assert.Equal(first, second);
        Assert.Contains("SubLine", first.Output);
        var grid = Grid(first.Output);
        Assert.Equal(2, Markers(grid));
        Assert.True(grid.Contains('║') || grid.Contains('#'));
    }

    [Theory]
    [InlineData("3 -2 5 8", 4)]   // A cross, including a negative Y coordinate
    [InlineData("8 6 11 9", 1)]   // Corner contact
    [InlineData("2 1 6 5", 0)]    // Strict containment
    [InlineData("10 1 12 5", 0)]  // Separate rectangles
    public async Task OnlyBoundaryPointsGetMarkers(string corners, int expected)
    {
        var result = await Run($"--graph 0 0 8 6 {corners}");
        Assert.Equal(0, result.ExitCode);
        var grid = Grid(result.Output);
        Assert.Equal(expected, Markers(grid));
        Assert.Contains("A", grid);
        Assert.Contains("B", grid);
        Assert.DoesNotContain("║", grid);
        Assert.DoesNotContain("═", grid);
        Assert.DoesNotContain("#", grid);
    }

    [Fact]
    public async Task ExtremeCoordinates_KeepOneUnitGapAndBothRectanglesVisible()
    {
        var result = await Run("--draw -2147483648 0 0 1 1 0 2147483647 1");
        Assert.Equal(0, result.ExitCode);
        var grid = Grid(result.Output);
        Assert.Equal(0, Markers(grid));
        Assert.Contains("-2147483648", grid);
        Assert.Contains("2147483647", grid);
        // The two vertical edges must have a blank cell between them.
        // Accept both the box-drawing characters and their ASCII equivalents.
        Assert.Matches(@"A\s+[│|]\s+[┆:]\s+B", grid);
        Assert.All(grid.Split('\n'), line => Assert.True(line.Length <= 80));
    }

    [Fact]
    public async Task InvalidRectangle_GivesAnErrorWithoutDrawing()
    {
        var result = await Run("--draw 0 0 0 6 8 2 11 5");
        Assert.Equal(1, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.Contains("positive width", result.Error);
    }

    // Use the printed ticks as the coordinate system. Fixed character offsets
    // would make these tests depend on the renderer's choice of scale.
    [Theory]
    [InlineData(4, 2, 11, 8, "(4, 6), (8, 2)")]
    [InlineData(3, -2, 5, 8, "(3, 0), (3, 6), (5, 0), (5, 6)")]
    [InlineData(2, 1, 6, 5, "None")]
    [InlineData(0, 0, 4, 3, "(0, 0), (0, 3), (4, 0)")]
    [InlineData(8, 0, 11, 6, "(8, 0), (8, 6)")]
    [InlineData(8, 2, 11, 5, "(8, 2), (8, 5)")]
    [InlineData(5, 6, 11, 9, "(5, 6), (8, 6)")]
    [InlineData(8, 6, 11, 9, "(8, 6)")]
    [InlineData(10, 1, 12, 5, "None")]
    [InlineData(0, 0, 8, 6, "(0, 0), (0, 6), (8, 0), (8, 6)")]
    [InlineData(-12, 2, 6, 7, "(0, 2), (6, 6)")]
    public async Task Drawing_PlacesPointsAndLabelsAtTheReportedCoordinates(
        int left, int bottom, int right, int top, string expectedPoints)
    {
        var result = await Run(FormattableString.Invariant($"--graph 0 0 8 6 {left} {bottom} {right} {top}"));
        Assert.Equal(0, result.ExitCode);
        Assert.Contains($"  Boundary points  {expectedPoints}{Environment.NewLine}", result.Output);

        string grid = Grid(result.Output);
        var plot = new Plot(grid);
        var points = Regex.Matches(expectedPoints, @"\((-?\d+), (-?\d+)\)");
        Assert.Equal(points.Count, Markers(grid));
        foreach (Match point in points)
        {
            int x = int.Parse(point.Groups[1].Value, CultureInfo.InvariantCulture);
            int y = int.Parse(point.Groups[2].Value, CultureInfo.InvariantCulture);
            plot.AssertMarker(x, y);
        }

        plot.AssertLabelInside('A', 0, 0, 8, 6);
        plot.AssertLabelInside('B', left, bottom, right, top);
    }

    [Fact]
    public async Task VerticalSharedEdge_ConnectsTheTwoMarkersInOneColumn()
    {
        var result = await Run("--draw 0 0 8 6 8 2 11 5");
        Assert.Equal(0, result.ExitCode);
        var plot = new Plot(Grid(result.Output));

        plot.AssertMarker(8, 5);
        plot.AssertMarker(8, 2);
        int column = plot.Column(8);
        int start = plot.Row(5);
        int end = plot.Row(2);
        Assert.True(end - start >= 2, "Expected a visible segment between the two markers.");
        for (int row = start + 1; row < end; row++)
            Assert.Contains(plot.Cell(row, column), "║#");
    }

    [Fact]
    public async Task HorizontalSharedEdge_ConnectsTheTwoMarkersInOneRow()
    {
        var result = await Run("--draw 0 0 8 6 5 6 11 9");
        Assert.Equal(0, result.ExitCode);
        var plot = new Plot(Grid(result.Output));

        plot.AssertMarker(5, 6);
        plot.AssertMarker(8, 6);
        int row = plot.Row(6);
        int start = plot.Column(5);
        int end = plot.Column(8);
        Assert.True(end - start >= 2, "Expected a visible segment between the two markers.");
        for (int column = start + 1; column < end; column++)
            Assert.Contains(plot.Cell(row, column), "═#");
    }

    [Theory]
    [InlineData("sv_SE.UTF-8")]
    [InlineData("ar_EG.UTF-8")]
    public async Task NegativeCoordinates_UseTheSameMinusSignInTextAndOnAxes(string locale)
    {
        var result = await Run("--draw -12 -4 0 2 -3 -8 6 0", locale);
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("(-12, -4) to (0, 2)", result.Output, StringComparison.Ordinal);
        Assert.Contains("(-3, -8) to (6, 0)", result.Output, StringComparison.Ordinal);
        Assert.Contains("(-3, -4), (0, 0)", result.Output, StringComparison.Ordinal);
        var plot = new Plot(Grid(result.Output));
        plot.AssertMarker(-3, -4);
        plot.AssertLabelInside('A', -12, -4, 0, 2);
        plot.AssertLabelInside('B', -3, -8, 6, 0);
    }

    private static string Grid(string output)
    {
        // The legend contains a sample point. Count only the markers below it.
        var parts = output.Split(Legend);
        Assert.Equal(2, parts.Length);
        return parts[1];
    }

    private static int Markers(string grid) => grid.Count(c => c is '●' or '*');

    private sealed class Plot
    {
        private readonly string[] lines;
        private readonly Dictionary<int, int> columns = new();
        private readonly Dictionary<int, int> rows = new();

        public Plot(string grid)
        {
            lines = grid.TrimEnd().Split(Environment.NewLine);
            // X labels are centered on their columns. Y labels start a row.
            foreach (Match tick in Regex.Matches(lines[^1], @"-?\d+"))
                columns.Add(int.Parse(tick.Value, CultureInfo.InvariantCulture), tick.Index + tick.Length / 2);

            for (int row = 0; row < lines.Length - 1; row++)
            {
                var tick = Regex.Match(lines[row], @"^\s*(-?\d+)");
                if (tick.Success)
                    rows.Add(int.Parse(tick.Groups[1].Value, CultureInfo.InvariantCulture), row);
            }
        }

        public int Column(int x) => columns[x];
        public int Row(int y) => rows[y];
        public char Cell(int row, int column) => lines[row][column];

        public void AssertMarker(int x, int y) =>
            Assert.Contains(Cell(Row(y), Column(x)), "●*");

        public void AssertLabelInside(char label, int left, int bottom, int right, int top)
        {
            int row = Assert.Single(Enumerable.Range(0, lines.Length), i => lines[i].Contains(label));
            int column = lines[row].IndexOf(label);
            Assert.InRange(row, Row(top) + 1, Row(bottom) - 1);
            Assert.InRange(column, Column(left) + 1, Column(right) - 1);
        }
    }

    private static async Task<(int ExitCode, string Output, string Error)> Run(
        string arguments = "", string? locale = null)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        // Linux uses LC_ALL to select the culture for the child process.
        if (locale != null)
            start.Environment["LC_ALL"] = locale;

        start.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "Rectangles.Console.dll"));
        foreach (string arg in arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            start.ArgumentList.Add(arg);

        using var app = Process.Start(start)!;
        // Drain both pipes while the app runs. Waiting first can block if
        // the ten drawings fill the output buffer.
        var output = app.StandardOutput.ReadToEndAsync();
        var error = app.StandardError.ReadToEndAsync();
        await app.WaitForExitAsync();
        return (app.ExitCode, await output, await error);
    }
}
