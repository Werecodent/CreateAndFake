using Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;
using Werecodent.CreateAndFake.Samples.Scenarios;
using Werecodent.CreateAndFake.Samples.SingleValue;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.GenericHandlers;

public sealed class FakeCreateHandlerTests() : AutoTester(typeof(FakeCreateHandler))
{
    protected override TesterMod OptionConfiguration { get; } =
        opt => opt with { DisableParameterMutationTests = true };

    [Fact]
    internal static void FakeCreateHandler_InternalOnly()
    {
        typeof(FakeCreateHandler).IsPublic.Assert().Is(false);
    }

    [Theory, RandomData]
    internal static void CreateSupported_VoidCovered([Fake] Holder<string> sample, string data)
    {
        sample.Assert(x => x.WriteValue(data)).ThrowsNoException();
    }

    [Fact]
    internal static void CreateSupported_WhyFakeNoWork()
    {
        Tools.Faker.Stub<Holder<string>>().Assert().IsNotNull();
    }

    [Theory, RandomData]
    internal static void CreateSupported_GenericsCovered([Fake] GenericSample<string> sample)
    {
        sample.Run("").Assert().IsNotNull();
    }
}
