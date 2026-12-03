using System.Reflection;
using Werecodent.CreateAndFake.Design.Exceptions;
using Werecodent.CreateAndFake.FakerTool.Engine;

namespace Werecodent.CreateAndFake.Tests.FakerTool.Engine;

public sealed class FakerChainerTests : AutoTester<FakerChainer>
{
    protected override TesterMod OptionConfiguration { get; } =
        opt =>
            opt with
            {
                IgnorableExceptions =
                [
                    typeof(ArgumentException),
                    typeof(InvalidOperationException),
                    typeof(ArgumentOutOfRangeException),
                    typeof(TargetInvocationException),
                    typeof(ToolException),
                ],
            };

    [Theory, RandomData]
    internal static void CreateFake_HandlesRecursionLoop([Stub] IFakerEngine engine)
    {
        new FakerChainer(Tools.Faker.Options, engine).CreateFake<object>([]).Assert().IsNotNull();

        new FakerChainer(Tools.Faker.Options, engine)
            .CreateFake(typeof(object), [])
            .Assert()
            .IsNotNull();
    }
}
