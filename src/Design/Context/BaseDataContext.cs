using Werecodent.CreateAndFake.Design.Randomization;

namespace Werecodent.CreateAndFake.Design.Context;

/// <summary>Bundles associated random values from data pools.</summary>
/// <param name="seed"><inheritdoc cref="Seed" path="/summary"/></param>
public abstract class BaseDataContext(int seed)
{
    /// <inheritdoc cref="IRandom.InitialSeed" />
    protected internal int Seed { get; } = seed;
}
