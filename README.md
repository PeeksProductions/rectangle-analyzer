# Rectangle analyzer

A C# library and console application for two axis-aligned rectangles. The analyzer
reports where their boundaries meet, whether either rectangle contains the other,
and how much of a side they share.

## Quick start

Use the **.NET 11 SDK**. From the repository root, run the ten built-in examples
with one command in PowerShell or a Linux shell.

```sh
dotnet run --project src/Rectangles.Console
```

The examples cover two and four crossings, strict containment, two shared edges,
all three types of adjacency, corner contact, separate rectangles, and identical
rectangles.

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

Here B's entire left side lies along part of A's right side. The two reported
points are the endpoints of that shared segment.

### Input and errors

- Use signed 32-bit integer coordinates. X increases to the right and Y increases upward.
- Supply either pair of opposite corners in either order. The console displays the
  normalized bottom-left and top-right corners.
- Both dimensions must be positive. Equal X coordinates give zero width and equal Y
  coordinates give zero height.
- Run `dotnet run --project src/Rectangles.Console -- --help` for usage. The short
  option `-h` also works.

The application exits with `0` for a successful analysis, the examples, or help.
It writes invalid input errors to standard error and exits with `1`.

## Reading the results

**The same two points can describe three different relationships.** Keep A fixed
at `(0, 0)` to `(8, 6)`. Each row below produces `(8, 2)` and `(8, 5)`.

| B's opposite corners | What happens at A's right side | A contains B | Adjacency |
|---|---|---|---|
| `(6, 2)` to `(11, 5)` | B crosses the side twice | False | `None` |
| `(6, 2)` to `(8, 5)` | B touches the side from inside A | True | `None` |
| `(8, 2)` to `(11, 5)` | B touches the side from outside A | False | `SubLine` |

### Containment

`Contains(outer, inner)` checks whether both coordinate ranges of the inner
rectangle fit within the outer rectangle's ranges. Boundaries count, so identical
rectangles contain each other. The console checks both directions because reversing
the arguments can change the answer.

### Boundary intersections

`GetIntersectionPoints(a, b)` checks A's vertical edges against B's horizontal
edges, then reverses their roles. A candidate point must lie on both finite edges.
A `HashSet<Point>` removes duplicates.

- A single corner contact contributes one point. Strict containment and separated
  rectangles both yield an empty set.
- A shared segment contributes its two endpoints. Two shared sides that meet at a
  corner contribute three distinct points. Identical rectangles yield four corners.
- The library returns an unordered set. The console sorts by X, then Y.

### Adjacency

`GetAdjacency(a, b)` checks opposing sides. When vertical sides align, it compares
their Y ranges. When horizontal sides align, it compares their X ranges. The
overlap starts at the larger lower bound and ends at the smaller upper bound.

| Result | Shared segment |
|---|---|
| `Proper` | Covers both complete sides |
| `SubLine` | Covers exactly one complete side |
| `Partial` | Covers part of each side |
| `None` | No positive-length segment between opposing sides |

Corner contact, containment, and overlapping interiors all yield `None`.
Swapping A and B preserves the adjacency classification and intersection points.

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
  custom input, validation messages, and output formatting. The library and console
  use only the .NET standard libraries.
- [Rectangles.Tests](tests/Rectangles.Tests) covers the models and algorithms,
  including null arguments, reversed corners, shared boundaries, symmetry, and
  extreme coordinates. NuGet restores xUnit, its Visual Studio test adapter,
  Microsoft.NET.Test.Sdk, and the Coverlet collector. The [test project](tests/Rectangles.Tests/Rectangles.Tests.csproj)
  specifies package versions.

Each operation in [RectangleAnalyzer](src/Rectangles.Core/Services/RectangleAnalyzer.cs)
takes **O(1) time and O(1) auxiliary space** for a pair of rectangles. Checking
intersections takes two passes of four candidate points each, regardless of the
dimensions. Adjacency compares interval endpoints directly to avoid overflow.
