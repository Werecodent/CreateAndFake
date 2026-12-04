using System.Reflection;
using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.Design.Types;
using Werecodent.CreateAndFake.FakerTool.Proxy;
using Werecodent.CreateAndFake.Faking;
using Werecodent.CreateAndFake.Fluent;
using Werecodent.CreateAndFake.RunnerTool;
using Werecodent.CreateAndFake.RunnerTool.Attributes;
using Xunit.Sdk;

namespace Werecodent.CreateAndFake.xUnit.v2;

/// <summary>
///     Flags <see cref="Xunit.TheoryAttribute"/> methods
///     to be populated with random values for testing.
/// </summary>
/// <remarks>
///     Earlier Parameters will be used to construct later Parameters if possible.<br/>
///     Use with Parameter attributes to control randomization behavior:
///     <list type="bullet"><item>
///         <see cref="CapAttribute"/>,
///         <see cref="CopyAttribute"/>,
///         <see cref="FakeAttribute"/>,
///         <see cref="InjectAttribute"/>,
///         <see cref="SizeAttribute"/>,
///         <see cref="StubAttribute"/> &amp;
///         <see cref="UniqueAttribute"/>
///     </item></list>
///     <example>
///         Example test:<code>
///         [Theory, RandomData]
///         internal static void Test([Size(2)] string data)
///         {
///             data.Length.Assert().Is(2);
///         }</code>
///     </example>
/// </remarks>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class RandomDataAttribute : DataAttribute, IRandomDataMarker
{
    /// <summary>Number of times to run the attached test.</summary>
    public int Trials { get; set; } = 1;

    /// <inheritdoc/>
    public override IEnumerable<object?[]> GetData(MethodInfo testMethod)
    {
        if (testMethod == null)
        {
            return [];
        }

        List<object?[]> results = [];
        for (int i = 0; i < Trials; i++)
        {
            try
            {
                ArgumentGuard.ThrowUponIterationLimit(
                    i,
                    Tools.Runner.Options.Design.IterationLimit
                );
                MethodCallWrapper data = Tools.Runner.CreateFor(testMethod, default);
                results.Add([.. data.Args.Select(FixArg)]);
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Test generation failure on {testMethod}= {e.Message}");
                break;
            }
        }
        return results;
    }

    /// <summary>Fixes <paramref name="arg"/> to be compatible with xUnit.</summary>
    /// <param name="arg">Generated Parameter argument to fix.</param>
    /// <returns><paramref name="arg"/>, modified if necessary.</returns>
    /// <remarks>Prevents crashes due to displaying <paramref name="arg"/> in results/windows.</remarks>
    private static object? FixArg(object? arg)
    {
        if (arg is IFaked faked)
        {
            if (arg is IReflectableType reflectable)
            {
                reflectable.GetTypeInfo().SetupReturn(typeof(Type), Times.Any);
            }
            if (arg is Type type)
            {
                type.UnderlyingSystemType.SetupReturn(typeof(Type).UnderlyingSystemType, Times.Any);
                type.FullName.SetupReturn(typeof(Type).FullName, Times.Any);
                type.IsArray.SetupReturn(typeof(Type).IsArray, Times.Any);
            }
            faked.ToString().SetupReturn(GenericConverter.ExpandName(faked), Times.Any);
        }
        return arg;
    }
}
