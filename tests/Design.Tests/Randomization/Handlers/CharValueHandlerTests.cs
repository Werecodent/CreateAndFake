using Werecodent.CreateAndFake.Design.Randomization.Handlers;

namespace Werecodent.CreateAndFake.Design.Tests.Randomization.Handlers;

public static class CharValueHandlerTests
{
    [Fact]
    internal static void CharValueHandler_InternalOnly()
    {
        typeof(CharValueHandler).IsPublic.Assert().Is(false);
    }
}
