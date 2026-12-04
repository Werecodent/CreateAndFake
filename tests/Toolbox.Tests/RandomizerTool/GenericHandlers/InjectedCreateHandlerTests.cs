using Werecodent.CreateAndFake.Design.Exceptions;
using Werecodent.CreateAndFake.FakerTool;
using Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;
using Werecodent.CreateAndFake.Samples.ErrorCases;
using Werecodent.CreateAndFake.Samples.SingleValue;
using Werecodent.CreateAndFake.Tests.FakerTool.TestSamples;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.GenericHandlers;

public sealed class InjectedCreateHandlerTests() : AutoTester(typeof(InjectedCreateHandler))
{
    protected override TesterMod OptionConfiguration { get; } =
        opt => opt with { DisableParameterMutationTests = true };

    [Fact]
    internal static void InjectedCreateHandler_InternalOnly()
    {
        typeof(InjectedCreateHandler).IsPublic.Assert().Is(false);
    }

    [Theory, RandomData]
    internal void CreateSupported_ValidInjections(Injected<InjectMockSample> sample)
    {
        sample.Fake<IOnlyMockSample>().Assert().IsNotNull();
        sample
            .Fake<IOnlyMockSample>(1)
            .Assert()
            .IsNotNull()
            .And()
            .IsNot(sample.Fake<IOnlyMockSample>());

        sample
            .Fake<IOnlyMockSample>()
            .Setup(m => m.FailIfNotMocked(), Behavior.Returns(false, Times.Once));
        sample.Dummy.TestIfMockedSeparately();
        sample.Fake<IOnlyMockSample>().Verify(Times.Once);
        sample.Verify();
    }

    [Fact]
    internal void CreateSupported_NoConstructorThrows()
    {
        Tools
            .Randomizer.Assert(x => x.Create<Injected<IUnimplementedSample>>())
            .Throws<ToolException>();
    }

    [Theory, RandomData]
    internal void CreateSupported_ValuesRandom(Injected<FakeHolderSample> sample)
    {
        sample.Dummy.Value1.Assert().IsNot(0);
        sample.Dummy.Value2.Assert().IsNotNull();
    }

    [Fact]
    internal void CreateSupported_TasksCreatable()
    {
        Tools.Randomizer.Create<Injected<Holder<Task>>>().Assert().IsNotNull();
        Tools.Randomizer.Create<Injected<Holder<Task<string>>>>().Assert().IsNotNull();
        Tools.Randomizer.Create<Injected<Holder<ValueTask>>>().Assert().IsNotNull();
        Tools.Randomizer.Create<Injected<Holder<ValueTask?>>>().Assert().IsNotNull();
        Tools.Randomizer.Create<Injected<Holder<ValueTask<string>>>>().Assert().IsNotNull();
    }
}
