using Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.GenericHandlers;

public sealed class AsyncEqualityComparerCreateHandlerTests()
    : AutoTester(typeof(AsyncEqualityComparerCreateHandler))
{
    protected override TesterMod OptionConfiguration { get; } =
        opt => opt with { DisableParameterMutationTests = true };

    [Fact]
    internal static void AsyncEqualityComparerCreateHandler_InternalOnly()
    {
        typeof(AsyncEqualityComparerCreateHandler).IsPublic.Assert().Is(false);
    }
}
