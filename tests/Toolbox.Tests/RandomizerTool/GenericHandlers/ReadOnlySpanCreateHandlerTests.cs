using Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.GenericHandlers;

public sealed class ReadOnlySpanCreateHandlerTests() : AutoTester(typeof(ReadOnlySpanCreateHandler))
{
    protected override TesterMod OptionConfiguration { get; } =
        opt => opt with { DisableParameterMutationTests = true };

    [Fact]
    internal static void ReadOnlySpanCreateHandler_InternalOnly()
    {
        typeof(ReadOnlySpanCreateHandler).IsPublic.Assert().Is(false);
    }
}
