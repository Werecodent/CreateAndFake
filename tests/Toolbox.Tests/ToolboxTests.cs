using System.Reflection;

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
                [typeof(int?)],
                TestContext.Current.CancellationToken
            );
        }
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
