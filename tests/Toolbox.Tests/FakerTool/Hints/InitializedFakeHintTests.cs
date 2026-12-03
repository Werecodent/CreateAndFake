using System.Globalization;
using Werecodent.CreateAndFake.Design.Exceptions;
using Werecodent.CreateAndFake.FakerTool.Hints;

namespace Werecodent.CreateAndFake.Tests.FakerTool.Hints;

public sealed class InitializedFakeHintTests : AutoTester<InitializedFakeHint>
{
    [Fact]
    internal static void TryToFake_OverridesBehavior()
    {
        Tools.Faker.Stub<CultureInfo>().Assert().IsNotNull();

        Tools
            .Faker.Assert(x =>
                x.Stub<CultureInfo>([], opt =>
                    opt with
                    {
                        Initializer = new()
                        {
                            Constructor = typeof(CultureInfo).GetConstructor([typeof(int)]),
                            Args = [null],
                        },
                    }
                )
            )
            .Throws<ConstructorIssueException>();
    }
}
