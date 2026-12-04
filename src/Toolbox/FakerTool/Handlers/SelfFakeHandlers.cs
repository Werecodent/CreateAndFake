using Werecodent.CreateAndFake.AsserterTool;
using Werecodent.CreateAndFake.FakerTool.Proxy;
using Werecodent.CreateAndFake.TesterTool;

namespace Werecodent.CreateAndFake.FakerTool.Handlers;

/// <summary>Holds a collection of related handlers.</summary>
internal static class SelfFakeHandlers
{
    /// <summary>Supported types and the methods used to generate them.</summary>
    internal static IEnumerable<IFakeHandler> Handlers { get; } =
    [
        new ConstructFakeHandler<Fake>(faker => new FakeInitializer()
        {
            Constructor = typeof(Fake).GetConstructor([typeof(IFaked)])!,
            Args = [faker.Stub<object>().Dummy],
        }),
        new ConstructFakeHandler<Asserter>(_ => new FakeInitializer()
        {
            Constructor = typeof(Asserter).GetConstructor([typeof(AsserterOptions)])!,
            Args = [Tools.Asserter.Options],
        }),
        new ConstructFakeHandler<Tester>(_ => new FakeInitializer()
        {
            Constructor = typeof(Tester).GetConstructor([typeof(TesterOptions)])!,
            Args = [Tools.Tester.Options],
        }),
    ];
}
