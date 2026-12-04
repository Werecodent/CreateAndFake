using System.Globalization;
using Werecodent.CreateAndFake.Design.Types;
using Werecodent.CreateAndFake.FakerTool.Engine;
using Werecodent.CreateAndFake.FakerTool.Handlers;
using Werecodent.CreateAndFake.FakerTool.Proxy;

namespace Werecodent.CreateAndFake.FakerTool.Hints;

/// <summary>Handles faking instances utilizing <see cref="IFakeHandler"/>s for <see cref="IFaker"/>.</summary>
public sealed class HandlerFakeHint : IFakeHint
{
    /// <summary>Supported types and the methods used to fake them.</summary>
    private static readonly IFakeHandler[] _Handlers =
    [
        new ConstructFakeHandler<CultureInfo>(_ => new FakeInitializer
        {
            Constructor = typeof(CultureInfo).GetConstructor([typeof(string)])!,
            Args = [CultureInfo.InvariantCulture.Name],
        }),
        new ConstructFakeHandler<Uri>(_ => new FakeInitializer
        {
            Constructor = typeof(Uri).GetConstructor([typeof(string)])!,
            Args = ["C:/"],
        }),
        new ConstructFakeHandler<Task>(_ => new FakeInitializer
        {
            Constructor = typeof(Task).GetConstructor([typeof(Action)])!,
            Args = [() => { }],
        }),
        new ConstructFakeHandler<StreamReader>(_ => new FakeInitializer
        {
            Constructor = typeof(StreamReader).GetConstructor([typeof(Stream)])!,
            Args = [new MemoryStream()],
        }),
        new ConstructFakeHandler<StreamWriter>(_ => new FakeInitializer
        {
            Constructor = typeof(StreamWriter).GetConstructor([typeof(Stream)])!,
            Args = [new MemoryStream()],
        }),
    ];

    private static readonly IDictionary<Type, IFakeHandler> _HandlersByType =
        TypeSupporter.GroupBySupportedType(_Handlers.Concat(SelfFakeHandlers.Handlers));

    /// <inheritdoc/>
    public int EnginePriority => (int)FakePriority.HandlerHint;

    /// <inheritdoc/>
    public IEnumerable<Type> SupportedTypes => _HandlersByType.Keys;

    /// <inheritdoc/>
    public FakeHintResult TryToFake(Type parent, IEnumerable<Type> interfaces, IFakerChainer faker)
    {
        return _HandlersByType.TryGetValue(parent, out IFakeHandler? handler)
            ? new(handler.FakeSupported(interfaces, faker))
            : FakeHintResult.None;
    }

    /// <inheritdoc/>
    public SetupHintResult TryToSetup(IFaked instance, IFakerChainer faker)
    {
        return SetupHintResult.None;
    }
}
