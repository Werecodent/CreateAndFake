using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Werecodent.CreateAndFake.Design.Comparisons;
using Werecodent.CreateAndFake.Design.Exceptions;
using Werecodent.CreateAndFake.ValuerTool.Engine;

namespace Werecodent.CreateAndFake.ValuerTool.Hints;

/// <inheritdoc/>
public sealed class AsyncValueEquatableCompareHint : CompareHint<IAsyncValueEquatable>
{
    /// <summary>Provides internal comparison to help triage.</summary>
    private static readonly PrivateObjectCompareHint _NestedHint = new();

    /// <inheritdoc/>
    public override int EnginePriority => (int)ComparePriority.AsyncValueEquatableHint;

    /// <inheritdoc/>
    protected override IAsyncEnumerable<Difference> CompareAsync(
        IAsyncValueEquatable expected,
        IAsyncValueEquatable actual,
        IValuerChainer chainer,
        CancellationToken canceler
    )
    {
        [ExcludeFromCodeCoverage] // Generated async code can only be partially covered.
        async IAsyncEnumerable<Difference> lazyCompareAsync(
            [EnumeratorCancellation] CancellationToken token
        )
        {
            token.ThrowIfCancellationRequested();

            if (!await expected.ValuesEqualAsync(actual, token).ConfigureAwait(false))
            {
                yield return new Difference(
                    $".{nameof(IAsyncValueEquatable.ValuesEqualAsync)}",
                    new Difference(true, false)
                );

                DifferenceHintAsyncResult byValues = _NestedHint.TryToAsyncCompare(
                    expected,
                    actual,
                    chainer,
                    token
                );
                if (byValues.HasData)
                {
                    await foreach (
                        Difference difference in byValues
                            .Data!.WithCancellation(canceler)
                            .ConfigureAwait(false)
                    )
                    {
                        yield return difference;
                    }
                }
            }
        }

        return lazyCompareAsync(canceler);
    }

    /// <inheritdoc/>
    protected override Task<int> GetHashCodeAsync(
        IAsyncValueEquatable item,
        IValuerChainer chainer,
        CancellationToken canceler
    )
    {
        return item.GetValueHashAsync(canceler);
    }

    /// <inheritdoc/>
    protected override IEnumerable<Difference> Compare(
        IAsyncValueEquatable expected,
        IAsyncValueEquatable actual,
        IValuerChainer chainer
    )
    {
        if (chainer.Options.SkipAsyncValues)
        {
            return [];
        }
        else
        {
            throw new EngineException(
                $"Cannot compare {nameof(Type)}s of '{nameof(IAsyncValueEquatable)}' in "
                    + $"synchronous context when {nameof(ValuerOptions.SkipAsyncValues)} "
                    + $"is {false}. Use an asynchronous method or override the setting."
            );
        }
    }

    /// <inheritdoc/>
    protected override int GetHashCode(IAsyncValueEquatable item, IValuerChainer chainer)
    {
        if (chainer.Options.SkipAsyncValues)
        {
            return 0;
        }
        else
        {
            throw new EngineException(
                $"Cannot hash {nameof(Type)}s of '{nameof(IAsyncValueEquatable)}' in "
                    + $"synchronous context when {nameof(ValuerOptions.SkipAsyncValues)} "
                    + $"is {false}. Use an asynchronous method or override the setting."
            );
        }
    }
}
