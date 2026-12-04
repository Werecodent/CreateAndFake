using Werecodent.CreateAndFake.Design.Data;

namespace Werecodent.CreateAndFake.Design.Tests.Data;

public sealed class AnimalDataTests() : AutoTester(typeof(AnimalData))
{
    [Fact]
    internal static void Values_Populated()
    {
        AnimalData.Values.Assert().IsNotEmpty();
    }
}
