using System.Reflection;
using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of <see cref="Nullable{T}"/> instances.</summary>
internal sealed class NullableCreateHandler : ICreateGenericHandler
{
    /// <summary>Method used to create a <see cref="Nullable"/>.</summary>
    /// <remarks>Dynamic can't be used due to creating the wrong type with subclasses.</remarks>
    private static readonly MethodInfo _NullableMaker = typeof(NullableCreateHandler).GetMethod(
        nameof(MakeNullableResult),
        BindingFlags.NonPublic | BindingFlags.Static
    )!;

    /// <inheritdoc/>
    public Type? SupportedType => typeof(Nullable<>);

    /// <inheritdoc/>
    public object? CreateSupported(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        Type contentType = type.GetGenericArguments().Single();
        object content = randomizer.Create(contentType);
        return _NullableMaker.MakeGenericMethod(contentType).Invoke(null, [content]);
    }

    /// <summary>Wraps <paramref name="item"/> in a nullable.</summary>
    /// <typeparam name="T">Content <see cref="Type"/> to wrap.</typeparam>
    /// <param name="item">Content to wrap.</param>
    /// <returns>The wrapped instance.</returns>
    private static T? MakeNullableResult<T>(T item)
        where T : struct
    {
        return new T?(item);
    }
}
