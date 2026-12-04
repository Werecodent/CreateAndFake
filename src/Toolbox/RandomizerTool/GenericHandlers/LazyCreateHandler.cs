using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of <see cref="Lazy{T}"/> instances.</summary>
internal sealed class LazyCreateHandler : ICreateGenericHandler
{
    /// <inheritdoc/>
    public Type? SupportedType => typeof(Lazy<>);

    /// <inheritdoc/>
    public object? CreateSupported(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        Type contentType = type.GetGenericArguments().Single();
        object content = randomizer.Create(typeof(Func<>).MakeGenericType(contentType));
        return Activator.CreateInstance(type, [content]);
    }
}
