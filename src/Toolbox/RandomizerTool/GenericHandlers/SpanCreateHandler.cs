using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of <see cref="Span{T}"/> instances.</summary>
internal sealed class SpanCreateHandler : ICreateGenericHandler
{
    /// <inheritdoc/>
    public Type? SupportedType => typeof(Span<>);

    /// <inheritdoc/>
    public object? CreateSupported(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        Type content = type.GetGenericArguments().Single();
        Type arrayType = Array.CreateInstance(content, 0).GetType();

        return randomizer.Create(arrayType);
    }
}
