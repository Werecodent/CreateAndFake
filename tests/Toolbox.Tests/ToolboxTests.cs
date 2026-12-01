using System.Reflection;
using Werecodent.CreateAndFake.Design.Randomization;
using Werecodent.CreateAndFake.Design.Tooling;
using Werecodent.CreateAndFake.FakerTool;
using Werecodent.CreateAndFake.Samples.Scenarios;

namespace Werecodent.CreateAndFake.Tests;

public sealed class ToolboxTests : AssemblyTester
{
    protected override Assembly CodeAssembly { get; } = Assembly.GetAssembly(typeof(ToolSet));

    [Fact]
    internal static async Task Toolbox_TestIndividual()
    {
        for (int i = 0; i < 100; i++)
        {
            await Tools.Tester.VerifyToolSetSupportAsync(
                [typeof(DesignOptions)],
                TestContext.Current.CancellationToken
            );
        }
    }

    [Fact]
    public static void Toolbox_StaticIntegration()
    {
        DataSample original = Tools.Randomizer.Create<DataSample>();
        DataSample variant = Tools.Mutator.Variant(original);
        DataSample dupe = Tools.Duplicator.Copy(original);

        Tools.Asserter.Is(original, dupe);
        Tools.Asserter.IsNot(original, variant);

        Fake<DataHolderSample> faked = Tools.Faker.Mock<DataHolderSample>();
        faked.Setup(d => d.HasNested(dupe), Behavior.Returns(true, Times.Once));

        Tools.Asserter.Is(
            true,
            faked.Dummy.HasNested(original),
            "Checking value equality for configured args."
        );
    }

    [Fact]
    public static void Toolbox_FluentIntegration()
    {
        DataSample original = typeof(DataSample).Tools().Create();
        DataSample variant = original.Tools().Variant();
        DataSample dupe = original.Tools().Copy();

        dupe.Assert().Is(original);
        variant.Assert().IsNot(original);

        DataHolderSample faked = typeof(DataHolderSample).Tools().Stub();
        faked.HasNested(dupe).SetupReturn(true, Times.Once);

        faked.HasNested(original).Assert().Is(true, "Checking value equality for configured args.");
    }

    [Theory, RandomData]
    public static void Toolbox_AttributeIntegration(
        DataSample original,
        [Copy] DataSample dupe,
        DataSample variant,
        [Stub] DataHolderSample faked
    )
    {
        dupe.Assert().Is(original);
        variant.Assert().IsNot(original);

        faked.HasNested(dupe).SetupReturn(true, Times.Once);

        faked.HasNested(original).Assert().Is(true, "Checking value equality for configured args.");
    }

    [Fact]
    public static void Toolbox_SeedIsDeterministic()
    {
        SeededRandom gen = new(5);

        gen.Next<int>().Assert().Is(-825260579);
        gen.Next<int>().Assert().Is(1292641934);
        gen.Next<int>().Assert().Is(140109521);

        gen.InitialSeed.Assert().Is(5);
        gen.Seed.Assert().Is(1338796877);
    }

    [Fact]
    internal static void Debug_Toolbox_RandomizerSupportedTypes()
    {
        Tools
            .Randomizer.SupportedTypes.Select(t => new
            {
                Type = t,
                Value = Tools.Randomizer.Create(t),
            })
            .Assert()
            .Debug();
    }
}
