namespace Rectangles.Core.Models;

/// <summary>Represents a point in the Cartesian plane.</summary>
/// <param name="X">The horizontal coordinate, increasing to the right.</param>
/// <param name="Y">The vertical coordinate, increasing upward.</param>
public readonly record struct Point(int X, int Y);
