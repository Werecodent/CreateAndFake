using Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.GenericHandlers;

public sealed class LazyCreateHandlerTests() : AutoTester(typeof(LazyCreateHandler))
{
    protected override TesterMod OptionConfiguration { get; } =
        opt => opt with { DisableParameterMutationTests = true };

    [Fact]
    internal static void LazyCreateHandler_InternalOnly()
    {
        typeof(LazyCreateHandler).IsPublic.Assert().Is(false);
    }
}
