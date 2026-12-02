using System.Reflection;
using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.RandomizerTool.Engine;
using Werecodent.CreateAndFake.ValuerTool;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of <see cref="IEqualityComparer{T}"/> instances.</summary>
internal sealed class EqualityComparerCreateHandler : ICreateGenericHandler
{
    /// <summary>Creator for <see cref="IEqualityComparer{T}"/> instances.</summary>
    private static readonly MethodInfo _ComparerMaker = typeof(IValuer).GetMethod(
        nameof(IValuer.ToComparer)
    )!;

    /// <inheritdoc/>
    public Type? SupportedType => typeof(IEqualityComparer<>);

    /// <inheritdoc/>
    public object? CreateSupported(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        return _ComparerMaker
            .MakeGenericMethod(type.GetGenericArguments().Single())
            .Invoke(randomizer.Options.Valuer, []);
    }
}
