using System.Reflection;
using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.Design.Comparisons;
using Werecodent.CreateAndFake.Design.Content;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of <see cref="AsyncHashSet{T}"/> instances.</summary>
internal sealed class AsyncHashSetCreateHandler : ICreateGenericHandler
{
    /// <summary>Method used to create collection contents.</summary>
    private static readonly MethodInfo _TaskMaker = typeof(AsyncHashSetCreateHandler).GetMethod(
        nameof(CreateContentItem),
        BindingFlags.Static | BindingFlags.NonPublic
    )!;

    /// <inheritdoc/>
    public Type? SupportedType => typeof(AsyncHashSet<>);

    /// <inheritdoc/>
    public object? CreateSupported(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        Type contentType = type.GetGenericArguments().Single();

        MethodInfo genericMaker = _TaskMaker.MakeGenericMethod(contentType);
        object contentFactory()
        {
            return genericMaker.Invoke(null, [randomizer])!;
        }

        return AsyncHashSet.CreateViaGeneratorAsync(
            randomizer.Options.NextCollectionSize(),
            (Func<object>)contentFactory,
            (dynamic)
                randomizer.Create(typeof(IAsyncEqualityComparer<>).MakeGenericType(contentType)),
            randomizer.Options.Design.IterationLimit,
            CancellationToken.None
        );
    }

    /// <summary>Creates a randomized item for the collection.</summary>
    /// <typeparam name="T">Content <see cref="Type"/> to create.</typeparam>
    /// <inheritdoc cref="CreateSupported"/>
    private static T CreateContentItem<T>(IRandomizerChainer randomizer)
    {
        return randomizer.Create<T>();
    }
}
