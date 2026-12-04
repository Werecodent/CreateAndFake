using Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.GenericHandlers;

public sealed class NullableCreateHandlerTests() : AutoTester(typeof(NullableCreateHandler))
{
    protected override TesterMod OptionConfiguration { get; } =
        opt => opt with { DisableParameterMutationTests = true };

    [Fact]
    internal static void NullableCreateHandler_InternalOnly()
    {
        typeof(NullableCreateHandler).IsPublic.Assert().Is(false);
    }
}
