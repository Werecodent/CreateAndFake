using Werecodent.CreateAndFake.FakerTool.Handlers;

namespace Werecodent.CreateAndFake.Tests.FakerTool.Handlers;

public sealed class ConstructFakeHandlerTests() : AutoTester(typeof(ConstructFakeHandler<>))
{
    protected override TesterMod OptionConfiguration { get; } =
        opt =>
            opt with
            {
                DisableNullRefExceptionTests = true,
                DisableParameterMutationTests = true,
            };
}
