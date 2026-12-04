using Werecodent.CreateAndFake.ValuerTool.Engine;

namespace Werecodent.CreateAndFake.ValuerTool.Hints;

/// <inheritdoc/>
public sealed class ValuerComparableCompareHint : CompareHint<IValuerComparable>
{
    /// <inheritdoc/>
    public override int EnginePriority => (int)ComparePriority.ValuerComparableHint;

    /// <inheritdoc/>
    protected override IEnumerable<Difference> Compare(
        IValuerComparable expected,
        IValuerComparable actual,
        IValuerChainer chainer
    )
    {
        return expected.Compare(actual, chainer);
    }

    /// <inheritdoc/>
    protected override int GetHashCode(IValuerComparable item, IValuerChainer chainer)
    {
        return item.GetValueHash(chainer);
    }
}
