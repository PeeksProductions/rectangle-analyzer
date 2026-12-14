# Rectangle analyzer

Compare two axis-aligned rectangles with a C# library or console app. Find where
their boundaries meet, whether one contains the other, and how much of a side
they share.

## Two-point abstraction

Each rectangle is defined by **two diagonally opposite corners**. Because the
sides are parallel to the X and Y axes, the two X values determine the left and
right edges, and the two Y values determine the bottom and top edges.

In the built-in examples, rectangle A uses `(0, 0)` and `(8, 6)`. The asterisks
mark those two input points.

```text
(0, 6) +---------------* (8, 6)
       |               |
       |       A       |
       |               |
(0, 0) *---------------+ (8, 0)
```

You can also use the other diagonal, `(0, 6)` and `(8, 0)`, to define the same
rectangle. Either pair works in either order.

## Quick start

With the **.NET 11 SDK** installed, run all ten examples from the repository root
in PowerShell or a Linux shell.

```sh
dotnet run --project src/Rectangles.Console
```

To draw each pair directly below its results, add `--draw` or `--graph` after
the `--` separator. Both flags do the same thing.

```sh
dotnet run --project src/Rectangles.Console -- --draw
```

### Same points, different relationships

Keep **A** (solid) fixed from `(0, 0)` to `(8, 6)` and change the X coordinates
of **B** (dashed). The **dots** mark boundary points and the **thick lines**
mark shared segments.

![B crosses A from (6, 2) to (11, 5), lies inside A from (6, 2) to (8, 5), or sits outside A from (8, 2) to (11, 5).](docs/diagrams/same-points.svg)

All three pairs return `(8, 2)` and `(8, 5)`. On the left, B crosses A's right
side twice. In the middle, B touches that side from inside A. On the right, B
touches it from outside A. Only the last pair is adjacent.

## Analyze your own rectangles

Pass eight space-separated integers after `--`. The first four describe two
opposite corners of A and the last four describe B. The order is
`Ax1 Ay1 Ax2 Ay2 Bx1 By1 Bx2 By2`.

```sh
dotnet run --project src/Rectangles.Console -- 0 0 8 6 8 2 11 5
```

```text
Custom rectangles
  A                (0, 0) to (8, 6)
  B                (8, 2) to (11, 5)
  A contains B     False
  B contains A     False
  Boundary points  (8, 2), (8, 5)
  Adjacency        SubLine
```

This reproduces the rightmost drawing. B's entire left side lies along part of
A's right side, so the console reports `SubLine`.

### Draw a custom pair

Put either flag before or after the eight coordinates. This command draws the
same example in the terminal.

```sh
dotnet run --project src/Rectangles.Console -- --graph 0 0 8 6 8 2 11 5
```

```text
  A ───   B ┄┄┄   ═ shared edge   ● boundary point

  6  ┌───────────────────────────────┐
     │                               │
  5  │                               ●┄┄┄┄┄┄┄┄┄┄┄┓
     │                               ║           ┆
     │                               ║           ┆
     │                               ║     B     ┆
     │               A               ║           ┆
     │                               ║           ┆
  2  │                               ●┄┄┄┄┄┄┄┄┄┄┄┛
     │                               │
     │                               │
     │                               │
  0  └───────────────────────────────┘
     0                               8          11
```

Read X along the bottom and Y up the left. The two dots mark the ends of the
shared edge. Try changing B's first X from `8` to `6` to see two crossings,
or to `9` to open a gap.

The drawing fits a small grid. Closely spaced edges may be spread apart so
they stay visible. The coordinate labels give the exact values. The console
uses ASCII symbols when its encoding isn't UTF-8. Redirecting output or setting
`NO_COLOR` turns off color.

### Input and errors

- Use signed 32-bit integer coordinates. X increases to the right and Y increases upward.
- The results and axis labels use the same minus sign (`-`) as the input, so you
  can copy negative coordinates back into a command on any regional setting.
- Supply either pair of opposite corners in either order. The console displays the
  normalized bottom-left and top-right corners.
- Both dimensions must be positive. Equal X coordinates give zero width and equal Y
  coordinates give zero height.
- Run `dotnet run --project src/Rectangles.Console -- --help` for usage. The short
  option `-h` also works.

The application exits with `0` for a successful analysis, the examples, or help.
It writes invalid input errors to standard error and exits with `1`.

## Reading the results

### Boundary intersections

Count the dots where the two outlines meet. In the last example, B passes all
the way through A. Their edges cross four times even though neither rectangle
has a corner inside the other.

![Separate rectangles have zero boundary points. Corner contact gives one, offset rectangles give two, and a cross gives four.](docs/diagrams/intersections.svg)

`GetIntersectionPoints(a, b)` checks A's vertical edges against B's horizontal
edges, then swaps their roles. A point must lie on both finite edges.
A `HashSet<Point>` counts a shared corner once, even if both passes find it.
The library returns an unordered set. The console sorts it by X, then Y.

### Containment

`Contains(outer, inner)` checks whether the inner rectangle fits within the
outer rectangle on **both axes**. Touching a boundary is allowed. A contains B
in all three examples below. B also contains A when the rectangles are identical.

![B fits entirely inside A, shares A's bottom and left edges, or coincides with A. The three cases report zero, three, and four boundary points.](docs/diagrams/containment.svg)

Why three dots in the middle? Each shared segment contributes its two endpoints.
The bottom-left corner belongs to both segments, so it appears only once.

### Adjacency

`GetAdjacency(a, b)` looks for a shared segment of positive length on opposing
sides. Follow the thick line to see how much of each side it covers.

![Proper covers two full sides. SubLine covers one full side. Partial covers only part of each side.](docs/diagrams/adjacency.svg)

| Result | Shared segment in the examples |
|---|---|
| `Proper` | Both vertical sides run from Y = 0 to 6. |
| `SubLine` | B's full left side runs from Y = 2 to 5 along A's longer side. |
| `Partial` | A's top and B's bottom overlap from X = 5 to 8. Both extend past the overlap. |
| `None` | A gap, a single corner, containment, or overlapping interiors. |

For vertical sides, compare the Y ranges. For horizontal sides, compare the X
ranges. The overlap starts at the larger lower bound and ends at the smaller
upper bound. Equal bounds mean corner contact. If the start exceeds the end,
there is a gap.

Swapping A and B preserves the adjacency classification and the intersection
points. The console checks containment in both directions because it can change.

## Build and test

Run these commands from the repository root to restore dependencies, build the
Release configuration, and run the test suite.

```sh
dotnet restore Rectangles.slnx
dotnet build Rectangles.slnx -c Release --no-restore
dotnet test Rectangles.slnx -c Release --no-build
```

To collect coverage for the geometry library, run the following command.
The report is named `coverage.cobertura.xml` under
`tests/Rectangles.Tests/TestResults/`.

```sh
dotnet test tests/Rectangles.Tests --collect "XPlat Code Coverage"
```

## Linux verification

The [Linux CI workflow](.github/workflows/linux-ci.yml) runs on Ubuntu 24.04
with the .NET 11 SDK for pushes and pull requests. You can also start it manually
from the repository's **Actions** tab.

After building in Release mode and running the unit tests, the workflow checks
that all ten examples produce results, the custom input above returns the two
expected endpoints and `SubLine`, and a zero-width rectangle exits with code `1`
and a validation message.

## Implementation and dependencies

- [Rectangles.Core](src/Rectangles.Core) defines the immutable [Point](src/Rectangles.Core/Models/Point.cs)
  and [Rectangle](src/Rectangles.Core/Models/Rectangle.cs) types. Width and height
  use 64-bit arithmetic so the full span of two 32-bit coordinates fits.
- [Rectangles.Console](src/Rectangles.Console/Program.cs) handles the demonstrations,
  custom input, and validation messages. [RectangleDrawing](src/Rectangles.Console/RectangleDrawing.cs)
  draws the outlines and the points returned by the analyzer. Both projects use
  only the .NET standard libraries.
- [Rectangles.Tests](tests/Rectangles.Tests) covers the models and algorithms,
  including null arguments, reversed corners, shared boundaries, symmetry, and
  extreme coordinates. Console tests check both drawing flags and use the printed
  axis labels to verify marker positions, shared edges, and rectangle labels.
  NuGet restores xUnit, its Visual Studio test adapter,
  Microsoft.NET.Test.Sdk, and the Coverlet collector. The [test project](tests/Rectangles.Tests/Rectangles.Tests.csproj)
  specifies package versions.

Each operation in [RectangleAnalyzer](src/Rectangles.Core/Services/RectangleAnalyzer.cs)
takes **O(1) time and O(1) auxiliary space** for a pair of rectangles. Checking
intersections takes two passes of four candidate points each, regardless of the
dimensions. Adjacency compares interval endpoints directly to avoid overflow.
