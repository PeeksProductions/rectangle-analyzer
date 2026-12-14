namespace Rectangles.Core.Enums;

/// <summary>
/// Classifies a shared segment on opposing sides. Adjacency requires
/// a positive length and disjoint interiors.
/// </summary>
public enum AdjacencyType
{
    /// <summary>Includes gaps, corner contact, containment and overlapping interiors.</summary>
    None,

    /// <summary>The shared segment covers both complete sides.</summary>
    Proper,

    /// <summary>The shared segment covers exactly one complete side.</summary>
    SubLine,

    /// <summary>The shared segment covers only part of each side.</summary>
    Partial
}
