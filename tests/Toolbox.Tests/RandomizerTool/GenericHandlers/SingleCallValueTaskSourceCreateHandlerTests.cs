using Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.GenericHandlers;

public sealed class SingleCallValueTaskSourceCreateHandlerTests()
    : AutoTester(typeof(SingleCallValueTaskSourceCreateHandler))
{
    protected override TesterMod OptionConfiguration { get; } =
        opt => opt with { DisableParameterMutationTests = true };

    [Fact]
    internal static void SingleCallValueTaskSourceCreateHandler_InternalOnly()
    {
        typeof(SingleCallValueTaskSourceCreateHandler).IsPublic.Assert().Is(false);
    }
}
