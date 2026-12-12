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