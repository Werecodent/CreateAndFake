using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.Design.Types;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.Hints;

/// <summary>Handles randomizing <see cref="Lazy{T}"/> instances for <see cref="IRandomizer"/>.</summary>
public sealed class LazyCreateHint : CreateHint
{
    /// <inheritdoc/>
    public override int EnginePriority => (int)CreatePriority.LazyHint;

    /// <inheritdoc/>
    public override IEnumerable<Type> SupportedTypes => [typeof(Lazy<>)];

    /// <inheritdoc/>
    public override CreateHintResult TryToCreate(Type type, IRandomizerChainer randomizer)
    {
        ArgumentGuard.ThrowIfNull(randomizer);

        Type? asGeneric = GenericConverter.AsGenericBase(type);
        if (asGeneric == typeof(Lazy<>))
        {
            Type contentType = type.GetGenericArguments().Single();
            object content = randomizer.Create(typeof(Func<>).MakeGenericType(contentType));
            return new(Activator.CreateInstance(type, [content]));
        }
        else
        {
            return CreateHintResult.None;
        }
    }
}
