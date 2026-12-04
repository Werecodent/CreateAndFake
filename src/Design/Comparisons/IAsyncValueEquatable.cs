namespace Werecodent.CreateAndFake.Design.Comparisons;

/// <summary>Provides value equality without changing the default reference equality.</summary>
/// <remarks>The Valuer tool will use the implemented behavior.</remarks>
public interface IAsyncValueEquatable
{
    /// <summary>Compares <see langword="this"/> to <paramref name="other"/> by value.</summary>
    /// <param name="other">Instance to compare <see langword="this"/> with.</param>
    /// <param name="canceler">Aborts execution if triggered.</param>
    /// <returns>
    ///     <see langword="true"/> if <see langword="this"/> is equal to
    ///     <paramref name="other"/> by value, <see langword="false"/> otherwise.
    /// </returns>
    Task<bool> ValuesEqualAsync(object? other, CancellationToken canceler);

    /// <summary>Computes an identifying hash code for <see langword="this"/> based upon value.</summary>
    /// <param name="canceler">Aborts execution if triggered.</param>
    /// <returns>The value computed hash code for <see langword="this"/>.</returns>
    Task<int> GetValueHashAsync(CancellationToken canceler);
}
