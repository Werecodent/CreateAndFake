using Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.GenericHandlers;

public sealed class EqualityComparerCreateHandlerTests()
    : AutoTester(typeof(EqualityComparerCreateHandler))
{
    protected override TesterMod OptionConfiguration { get; } =
        opt => opt with { DisableParameterMutationTests = true };

    [Fact]
    internal static void EqualityComparerCreateHandler_InternalOnly()
    {
        typeof(EqualityComparerCreateHandler).IsPublic.Assert().Is(false);
    }
}
