using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.Hints;

/// <summary>Handles randomizing ref/out values for <see cref="IRandomizer"/>.</summary>
public sealed class ByRefCreateHint : CreateHint
{
    /// <inheritdoc/>
    public override int EnginePriority => (int)CreatePriority.ByRefHint;

    /// <inheritdoc/>
    public override IEnumerable<Type> SupportedTypes => [];

    /// <inheritdoc/>
    public override CreateHintResult TryToCreate(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        if (type.Name.EndsWith("&", StringComparison.Ordinal))
        {
            return new(randomizer.Create(Type.GetType(type.FullName!.Trim('&'))!));
        }
        else
        {
            return CreateHintResult.None;
        }
    }
}
