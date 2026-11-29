using Werecodent.CreateAndFake.Design.Comparisons;
using Werecodent.CreateAndFake.Samples.Scenarios;
using Werecodent.CreateAndFake.ValuerTool.Hints;

namespace Werecodent.CreateAndFake.Tests.ValuerTool.Hints;

public sealed class AsyncValueEquatableCompareHintTests
    : CompareHintTestBase<AsyncValueEquatableCompareHint>
{
    private static readonly Type[] _ValidTypes =
    [
        typeof(IAsyncValueEquatable),
        typeof(AsyncValueEquatableSample),
    ];

    protected override bool RequiresAsync { get; } = true;

    public AsyncValueEquatableCompareHintTests()
        : base(_ValidTypes) { }
}
