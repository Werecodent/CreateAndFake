using System.Reflection;
using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.Design.Content;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of <see cref="ValueTask{T}"/> instances.</summary>
internal sealed class ValueTaskCreateHandler : ICreateGenericHandler
{
    /// <summary>Method used to create a completed <see cref="ValueTask"/>.</summary>
    /// <remarks>Dynamic can't be used due to creating the wrong type with subclasses.</remarks>
    private static readonly MethodInfo _ValueTaskMaker = typeof(ValueTaskCreateHandler).GetMethod(
        nameof(CreateValueTaskAsync),
        BindingFlags.NonPublic | BindingFlags.Static
    )!;

    /// <inheritdoc/>
    public Type? SupportedType => typeof(ValueTask<>);

    /// <inheritdoc/>
    public object? CreateSupported(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        Type contentType = type.GetGenericArguments().Single();
        return _ValueTaskMaker
            .MakeGenericMethod(contentType)
            .Invoke(null, [randomizer.Create(contentType), randomizer]);
    }

    private static ValueTask<T> CreateValueTaskAsync<T>(T content, IRandomizerChainer randomizer)
    {
        return new ValueTask<T>(
            new SingleCallValueTaskSource<T>(content),
            randomizer.Create<short>()
        );
    }
}
