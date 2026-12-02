using Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.GenericHandlers;

public sealed class SpanCreateHandlerTests() : AutoTester(typeof(SpanCreateHandler))
{
    protected override TesterMod OptionConfiguration { get; } =
        opt => opt with { DisableParameterMutationTests = true };

    [Fact]
    internal static void SpanCreateHandler_InternalOnly()
    {
        typeof(SpanCreateHandler).IsPublic.Assert().Is(false);
    }
}
