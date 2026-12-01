using Werecodent.CreateAndFake.FakerTool;
using Werecodent.CreateAndFake.Samples.Scenarios;

namespace Werecodent.CreateAndFake.Samples.Tests.Scenarios;

public sealed class RefSampleTests : AutoTester<RefSample>
{
    [Theory, RandomData]
    public static void ReturnValue_RandomizedSetsOutToo([Fake] RefSample fake)
    {
        int input = 0;
        fake.ReturnValue(ref input).Assert().IsNotNull();
    }
}
