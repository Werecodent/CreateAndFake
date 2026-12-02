using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.Design.Types;
using Werecodent.CreateAndFake.RandomizerTool.Engine;
using Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

namespace Werecodent.CreateAndFake.RandomizerTool.Hints;

/// <summary>
///     Handles randomizing <see cref="ICreateGenericHandler"/> supported types for <see cref="IRandomizer"/>.
/// </summary>
public sealed class GenericHandlerCreateHint : CreateHint
{
    /// <inheritdoc/>
    public override int EnginePriority => (int)CreatePriority.GenericHandlerHint;

    /// <summary>Supported types and the methods used to generate them.</summary>
    private static readonly ICreateGenericHandler[] _Creators =
    [
        new AsyncEqualityComparerCreateHandler(),
        new AsyncHashSetCreateHandler(),
        new AsyncListCreateHandler(),
        new EqualityComparerCreateHandler(),
        new FakeCreateHandler(),
        new InjectedCreateHandler(),
        new LazyCreateHandler(),
        new NullableCreateHandler(),
        new ReadOnlySpanCreateHandler(),
        new SingleCallValueTaskSourceCreateHandler(),
        new SpanCreateHandler(),
        new ValueTaskCreateHandler(),
    ];

    internal static readonly IDictionary<Type, ICreateGenericHandler[]> _CreatorsByType =
        TypeSupporter.GroupByInheritance(_Creators);

    /// <inheritdoc/>
    public override IEnumerable<Type> SupportedTypes => _CreatorsByType.Keys;

    /// <inheritdoc/>
    public override CreateHintResult TryToCreate(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(randomizer);

        Type? baseType = GenericConverter.AsGenericBase(type);

        if (
            baseType != null
            && _CreatorsByType.TryGetValue(baseType, out ICreateGenericHandler[]? creators)
        )
        {
            return new(randomizer.Options.Gen.NextItem(creators).CreateSupported(type, randomizer));
        }
        else
        {
            return CreateHintResult.None;
        }
    }
}
