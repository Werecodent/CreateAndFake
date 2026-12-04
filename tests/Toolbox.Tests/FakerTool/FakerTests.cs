using System.Reflection;
using Werecodent.CreateAndFake.Design.Exceptions;
using Werecodent.CreateAndFake.FakerTool;
using Werecodent.CreateAndFake.FakerTool.Proxy;
using Werecodent.CreateAndFake.Samples.Scenarios;
using Werecodent.CreateAndFake.Tests.FakerTool.TestSamples;

namespace Werecodent.CreateAndFake.Tests.FakerTool;

public sealed class FakerTests : AutoTester<Faker>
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

    [Fact]
    internal static void New_NullValuerValid()
    {
        new Faker(Tools.Faker.Options with { Valuer = null }).Assert().Pass();
    }

    [Fact]
    internal static void Mock_SampleWorks()
    {
        Fake<DataHolderSample> sample = Tools.Faker.Mock<DataHolderSample>();
        sample.ThrowByDefault.Assert().Is(true);
        sample.Dummy.Assert(x => x.HasNested(sample.Dummy.NestedValue)).Throws<FakeCallException>();
    }

    [Fact]
    internal static void Mock_OverridesWork()
    {
        Tools.Faker.Mock<DataHolderSample>().Assert().IsNotNull();
        Tools.Faker.Mock<DataHolderSample>(opt => opt).Assert().IsNotNull();
        Tools.Faker.Mock<DataHolderSample>([]).Assert().IsNotNull();
        Tools.Faker.Mock<DataHolderSample>([], null).Assert().IsNotNull();
        Tools.Faker.Mock(typeof(DataHolderSample)).Assert().IsNotNull();
        Tools.Faker.Mock(typeof(DataHolderSample), opt => opt).Assert().IsNotNull();
        Tools.Faker.Mock(typeof(DataHolderSample), []).Assert().IsNotNull();
        Tools.Faker.Mock(typeof(DataHolderSample), [], null).Assert().IsNotNull();
    }

    [Fact]
    internal static void Stub_SampleWorks()
    {
        Fake<DataHolderSample> sample = Tools.Faker.Stub<DataHolderSample>();
        sample.ThrowByDefault.Assert().Is(false);
        sample.Dummy.HasNested(null).Assert().Is(false);
    }

    [Fact]
    internal static void Stub_OverridesWork()
    {
        Tools.Faker.Stub<DataHolderSample>().Assert().IsNotNull();
        Tools.Faker.Stub<DataHolderSample>(opt => opt).Assert().IsNotNull();
        Tools.Faker.Stub<DataHolderSample>([]).Assert().IsNotNull();
        Tools.Faker.Stub<DataHolderSample>([], null).Assert().IsNotNull();
        Tools.Faker.Stub(typeof(DataHolderSample)).Assert().IsNotNull();
        Tools.Faker.Stub(typeof(DataHolderSample), opt => opt).Assert().IsNotNull();
        Tools.Faker.Stub(typeof(DataHolderSample), []).Assert().IsNotNull();
        Tools.Faker.Stub(typeof(DataHolderSample), [], null).Assert().IsNotNull();
    }

    [Fact]
    internal static void Supports_InvalidTypesFalse()
    {
        Tools.Faker.Supports<int>().Assert().Is(false);
        Tools.Faker.Supports<Array>().Assert().Is(false);
        Tools.Faker.Supports<InternalSample>().Assert().Is(false);
        Tools.Faker.Supports(typeof(void*)).Assert().Is(false);
        Tools.Faker.Supports(typeof(ConstraintSample<,>)).Assert().Is(false);
    }

    [Fact]
    internal static void InjectMocks_AreMocks()
    {
        Injected<FakeHolderSample> sample = Tools.Faker.InjectMocks<FakeHolderSample>();

        sample.Dummy.Sample1.Assert(x => x.Calc()).Throws<FakeCallException>();
        sample.Dummy.Sample2.Assert(x => x.Text).Throws<FakeCallException>();
    }

    [Fact]
    internal static void InjectMocks_OverridesWork()
    {
        Tools.Faker.InjectMocks<FakeHolderSample>().Assert().IsNotNull();
        Tools.Faker.InjectMocks<FakeHolderSample>([]).Assert().IsNotNull();
    }

    [Fact]
    internal static void InjectStubs_AreStubs()
    {
        Injected<FakeHolderSample> sample = Tools.Faker.InjectStubs<FakeHolderSample>();

        sample.Dummy.Sample1.Calc().Assert().Is(0);
        sample.Dummy.Sample2.Text.Assert().IsNull();
    }

    [Fact]
    internal static void InjectStubs_OverridesWork()
    {
        Tools.Faker.InjectStubs<FakeHolderSample>().Assert().IsNotNull();
        Tools.Faker.InjectStubs<FakeHolderSample>([]).Assert().IsNotNull();
    }
}
