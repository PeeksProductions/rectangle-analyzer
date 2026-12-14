using Rectangles.Core.Models;
using Rectangles.Core.Services;

namespace Rectangles.Tests.Services;

public class NullArgumentTests
{
    /* 
     * On "null-forgiving," or "null!"
     * This is an appropriate use in a unit test because we're deliberately providing invalid input.
     */
    private static readonly Rectangle Valid =
        new(new Point(0, 0), new Point(8, 6));

    [Fact]
    public void Contains_RejectsNullOuter()
    {
        Assert.Throws<ArgumentNullException>(
            "outerRectangle",
            () => RectangleAnalyzer.Contains(null!, Valid));
    }

    [Fact]
    public void Contains_RejectsNullInner()
    {
        Assert.Throws<ArgumentNullException>(
            "innerRectangle",
            () => RectangleAnalyzer.Contains(Valid, null!));
    }

    [Fact]
    public void Intersection_RejectsNullFirst()
    {
        Assert.Throws<ArgumentNullException>(
            "firstRectangle",
            () => RectangleAnalyzer.GetIntersectionPoints(null!, Valid));
    }

    [Fact]
    public void Intersection_RejectsNullSecond()
    {
        Assert.Throws<ArgumentNullException>(
            "secondRectangle",
            () => RectangleAnalyzer.GetIntersectionPoints(Valid, null!));
    }

    [Fact]
    public void Adjacency_RejectsNullFirst()
    {
        Assert.Throws<ArgumentNullException>(
            "firstRectangle",
            () => RectangleAnalyzer.GetAdjacency(null!, Valid));
    }

    [Fact]
    public void Adjacency_RejectsNullSecond()
    {
        Assert.Throws<ArgumentNullException>(
            "secondRectangle",
            () => RectangleAnalyzer.GetAdjacency(Valid, null!));
    }
}