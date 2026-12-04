namespace Werecodent.CreateAndFake.Design.Data;

/// <summary>Associated state data.</summary>
internal sealed class StateDetails
{
    /// <summary>Name for the state.</summary>
    internal required string Name { get; init; }

    /// <summary>Shortened identifier.</summary>
    internal required string Abbreviation { get; init; }

    /// <summary>Capitol city for the state.</summary>
    internal required string Capitol { get; init; }
}
