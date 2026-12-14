using System.Diagnostics;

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

    private static string Grid(string output)
    {
        // The legend contains a sample point. Count only the markers below it.
        var parts = output.Split(Legend);
        Assert.Equal(2, parts.Length);
        return parts[1];
    }

    private static int Markers(string grid) => grid.Count(c => c is '●' or '*');

    private static async Task<(int ExitCode, string Output, string Error)> Run(string arguments = "")
    {
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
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
