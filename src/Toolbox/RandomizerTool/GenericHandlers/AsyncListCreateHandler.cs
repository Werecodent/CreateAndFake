using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.Design.Content;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of <see cref="AsyncList{T}"/> instances.</summary>
internal sealed class AsyncListCreateHandler : ICreateGenericHandler
{
    /// <inheritdoc/>
    public Type? SupportedType => typeof(AsyncList<>);

    /// <inheritdoc/>
    public object? CreateSupported(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(type, randomizer);

        Type contentType = type.GetGenericArguments().Single();

        dynamic backingData = randomizer.Create(typeof(List<>).MakeGenericType(contentType), _ =>
            randomizer.Options
        );

        return AsyncSeriesHelper.CreateFromAsync(backingData, int.MaxValue);
    }
}
