using Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.GenericHandlers;

public sealed class ValueTaskCreateHandlerTests() : AutoTester(typeof(ValueTaskCreateHandler))
{
    protected override TesterMod OptionConfiguration { get; } =
        opt => opt with { DisableParameterMutationTests = true };

    [Fact]
    internal static void ValueTaskCreateHandler_InternalOnly()
    {
        typeof(ValueTaskCreateHandler).IsPublic.Assert().Is(false);
    }
}
