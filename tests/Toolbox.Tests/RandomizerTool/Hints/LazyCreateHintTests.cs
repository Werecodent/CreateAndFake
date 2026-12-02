using Werecodent.CreateAndFake.RandomizerTool.Hints;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.Hints;

public sealed class LazyCreateHintTests : CreateHintTestBase<LazyCreateHint>
{
    private static readonly Type[] _ValidTypes = [typeof(Lazy<string>), typeof(Lazy<int>)];

    public LazyCreateHintTests()
        : base(_ValidTypes) { }
}
