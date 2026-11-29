using Werecodent.CreateAndFake.Design.Comparisons;
using Werecodent.CreateAndFake.Design.Types;

namespace Werecodent.CreateAndFake.Samples.Scenarios;

[ValidSample]
public class AsyncValueEquatableSample : IAsyncValueEquatable
{
    public Task<string>? StringValue { get; set; }

    public Task<int>? NumberValue;

    public virtual async Task<bool> ValuesEqualAsync(object? other, CancellationToken canceler)
    {
        return (other is AsyncValueEquatableSample sample)
            && await (StringValue ?? Task.FromResult("")).ConfigureAwait(false)
                == await (sample.StringValue ?? Task.FromResult("")).ConfigureAwait(false)
            && await (NumberValue ?? Task.FromResult(0)).ConfigureAwait(false)
                == await (sample.NumberValue ?? Task.FromResult(0)).ConfigureAwait(false);
    }

    public virtual async Task<int> GetValueHashAsync(CancellationToken canceler)
    {
        return ValueComparer.Use.GetHashCode(
            await (StringValue ?? Task.FromResult("")).ConfigureAwait(false),
            await (NumberValue ?? Task.FromResult(0)).ConfigureAwait(false)
        );
    }

    public override string ToString()
    {
        return GenericConverter.ExpandName(GetType());
    }
}
