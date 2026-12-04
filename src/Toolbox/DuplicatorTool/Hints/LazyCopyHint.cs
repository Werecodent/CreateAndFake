using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.DuplicatorTool.Engine;

namespace Werecodent.CreateAndFake.DuplicatorTool.Hints;

/// <summary>Handles cloning <see cref="Lazy{T}"/> instances for <see cref="IDuplicator"/>.</summary>
public sealed class LazyCopyHint : CopyHint
{
    /// <inheritdoc/>
    public override int EnginePriority => (int)CopyPriority.LazyHint;

    /// <inheritdoc/>
    public override IEnumerable<Type> SupportedTypes => [typeof(Lazy<>)];

    /// <inheritdoc/>
    public override CopyHintResult TryCopy(object source, IDuplicatorChainer duplicator)
    {
        ArgumentGuard.ThrowIfNull(source);

        if (source.GetType().Inherits(typeof(Lazy<>)))
        {
            return new(CopyLazy((dynamic)source, duplicator));
        }
        else
        {
            return CopyHintResult.None;
        }
    }

    /// <typeparam name="T">Content <see cref="Type"/>.</typeparam>
    /// <inheritdoc cref="TryCopy"/>
    private static Lazy<T> CopyLazy<T>(Lazy<T> source, IDuplicator duplicator)
    {
        return new Lazy<T>(() => duplicator.Copy(source.Value));
    }
}
