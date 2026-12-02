using Werecodent.CreateAndFake.Design.Data;

namespace Werecodent.CreateAndFake.Design.Tests.Data;

public sealed class AddressDataTests() : AutoTester(typeof(AddressData))
{
    [Fact]
    internal static void States_Populated()
    {
        AddressData.States.Assert().IsNotEmpty();
    }
}
