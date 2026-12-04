using Werecodent.CreateAndFake.FakerTool.Handlers;

namespace Werecodent.CreateAndFake.Tests.FakerTool.Handlers;

public sealed class SelfFakeHandlersTests() : AutoTester(typeof(SelfFakeHandlers))
{
    [Fact]
    internal static void SelfFakeHandlers_InternalOnly()
    {
        typeof(SelfFakeHandlers).IsPublic.Assert().Is(false);
    }
}
