using Werecodent.CreateAndFake.Design.Data;

namespace Werecodent.CreateAndFake.Design.Tests.Data;

public sealed class MaterialDataTests() : AutoTester(typeof(MaterialData))
{
    [Fact]
    internal static void Values_Populated()
    {
        MaterialData.Values.Assert().IsNotEmpty();
    }
}
