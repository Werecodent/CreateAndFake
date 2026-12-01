using Werecodent.CreateAndFake.FakerTool;
using Werecodent.CreateAndFake.Samples.Scenarios;

namespace Werecodent.CreateAndFake.Samples.Tests.Scenarios;

public sealed class OutSampleTests : AutoTester<OutSample>
{
    [Theory, RandomData]
    public static void ReturnValue_RandomizedSetsOutToo([Fake] OutSample fake)
    {
        fake.ReturnValue(out int _).Assert().IsNotNull();
    }
}
