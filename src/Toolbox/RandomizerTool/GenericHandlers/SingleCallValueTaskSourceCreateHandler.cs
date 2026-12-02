using System.Reflection;
using System.Threading.Tasks.Sources;
using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.Design.Content;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of <see cref="SingleCallValueTaskSource{T}"/> instances.</summary>
internal sealed class SingleCallValueTaskSourceCreateHandler : ICreateGenericHandler
{
    /// <summary>Method used to create a completed <see cref="IValueTaskSource"/>.</summary>
    /// <remarks>Dynamic can't be used due to creating the wrong type with subclasses.</remarks>
    private static readonly MethodInfo _ValueSourceMaker =
        typeof(SingleCallValueTaskSourceCreateHandler).GetMethod(
            nameof(CreateSource),
            BindingFlags.NonPublic | BindingFlags.Static
        )!;

    /// <inheritdoc/>
    public Type? SupportedType => typeof(SingleCallValueTaskSource<>);

    /// <inheritdoc/>
    public object? CreateSupported(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        Type contentType = type.GetGenericArguments().Single();
        object content = randomizer.Create(contentType);
        return _ValueSourceMaker.MakeGenericMethod(contentType).Invoke(null, [content]);
    }

    private static SingleCallValueTaskSource<T> CreateSource<T>(T content)
    {
        return new SingleCallValueTaskSource<T>(content);
    }
}
