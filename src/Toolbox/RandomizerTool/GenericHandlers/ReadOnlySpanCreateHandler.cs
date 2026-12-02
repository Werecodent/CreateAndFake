using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of <see cref="ReadOnlySpan{T}"/> instances.</summary>
internal sealed class ReadOnlySpanCreateHandler : ICreateGenericHandler
{
    /// <inheritdoc/>
    public Type? SupportedType => typeof(ReadOnlySpan<>);

    /// <inheritdoc/>
    public object? CreateSupported(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        Type content = type.GetGenericArguments().Single();
        Type arrayType = Array.CreateInstance(content, 0).GetType();

        return randomizer.Create(arrayType);
    }
}
