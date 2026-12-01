using System.Reflection;
using Werecodent.CreateAndFake.RandomizerTool.Hints;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.Hints;

public sealed class ByRefCreateHintTests : CreateHintTestBase<ByRefCreateHint>
{
    private static readonly Type[] _ValidTypes =
    [
        typeof(ByRefCreateHintTests)
            .GetMethod(nameof(RefIntMethod), BindingFlags.NonPublic | BindingFlags.Static)
            .GetParameters()[0]
            .ParameterType,
        typeof(ByRefCreateHintTests)
            .GetMethod(nameof(OutStringMethod), BindingFlags.NonPublic | BindingFlags.Static)
            .GetParameters()[0]
            .ParameterType,
    ];

    public ByRefCreateHintTests()
        : base(_ValidTypes) { }

    private static void RefIntMethod(ref int value)
    {
        value = 0;
    }

    private static void OutStringMethod(out string value)
    {
        value = "";
    }
}
