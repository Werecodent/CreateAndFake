using System.Reflection;
using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.Design.Comparisons;
using Werecodent.CreateAndFake.RandomizerTool.Engine;
using Werecodent.CreateAndFake.ValuerTool;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of <see cref="IAsyncEqualityComparer{T}"/> instances.</summary>
internal sealed class AsyncEqualityComparerCreateHandler : ICreateGenericHandler
{
    /// <summary>Creator for <see cref="IAsyncEqualityComparer{T}"/> instances.</summary>
    private static readonly MethodInfo _AsyncComparerMaker = typeof(IValuer).GetMethod(
        nameof(IValuer.ToAsyncComparer)
    )!;

    /// <inheritdoc/>
    public Type? SupportedType => typeof(IAsyncEqualityComparer<>);

    /// <inheritdoc/>
    public object? CreateSupported(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        return _AsyncComparerMaker
            .MakeGenericMethod(type.GetGenericArguments().Single())
            .Invoke(randomizer.Options.Valuer, []);
    }
}
