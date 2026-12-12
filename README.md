# Rectangles

A C# implementation of geometric algorithms for analyzing relationships
between two axis-aligned rectangles.

## Features

- Intersection detection
- Containment detection
- Adjacency classification

## Technology

- C#
- .NET 11
- xUnit

## Design decisions and assumptions

- Rectangles are axis-aligned.
- Coordinates use 32-bit integers.
- Width and height use 64-bit integers to prevent arithmetic overflow.
- Rectangles are immutable.
- Either pair of opposite corners may be supplied in any order.
- Rectangles must have a positive width and height.

## Algorithms

### Containment

Containment is inclusive. A rectangle is considered contained
when all four of its boundaries fall within or coincide with
the corresponding boundaries of the outer rectangle.

Identical rectangles are considered to contain each other.

Containment is directional. Reversing the arguments may
produce a different result.

### Intersection

Intersection identifies the unique points shared by the
boundaries of two axis-aligned rectangles.

The algorithm compares the vertical edges of the first
rectangle against the horizontal edges of the second
rectangle, then repeats the comparison in reverse.

A HashSet eliminates duplicate intersection points.

#### Boundary conventions

- Corner touching produces one intersection point.
- Strict containment produces no boundary intersection points.
- Shared line segments are represented by their endpoints.
- Identical rectangles return four unique corner points.
- The order of returned points is unspecified.
- Reversing the rectangles produces the same result.

The intersection point collection does not independently
classify shared line segments. Adjacency is evaluated separately.

### Adjacency

Two rectangles are adjacent when opposing sides share
a line segment of positive length and their interiors
do not overlap.

The algorithm checks for matching opposing boundaries
and calculates the overlapping interval along the
perpendicular axis.

#### Classifications

- Proper — Both complete sides coincide.
- SubLine — One complete side lies within a longer side.
- Partial — A portion of each side is shared.
- None — No qualifying shared segment exists.

#### Boundary conventions

- Corner touching does not constitute adjacency.
- Identical rectangles are not adjacent.
- Containment does not constitute adjacency.
- Overlapping interiors do not constitute adjacency.
- Reversing the arguments produces the same classification.