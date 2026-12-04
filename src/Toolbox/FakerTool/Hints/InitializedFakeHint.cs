using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.FakerTool.Engine;
using Werecodent.CreateAndFake.FakerTool.Proxy;

namespace Werecodent.CreateAndFake.FakerTool.Hints;

/// <summary>Handles constructor overrides for <see cref="IFaker"/>.</summary>
public sealed class InitializedFakeHint : IFakeHint
{
    /// <inheritdoc/>
    public int EnginePriority => (int)FakePriority.InitializedHint;

    /// <inheritdoc/>
    public IEnumerable<Type> SupportedTypes => [];

    /// <inheritdoc/>
    public FakeHintResult TryToFake(Type parent, IEnumerable<Type> interfaces, IFakerChainer faker)
    {
        ArgumentGuard.ThrowIfNull(faker);

        return (faker.Options.Initializer != null)
            ? new(faker.CreateFake(parent, interfaces))
            : FakeHintResult.None;
    }

    /// <inheritdoc/>
    public SetupHintResult TryToSetup(IFaked instance, IFakerChainer faker)
    {
        return SetupHintResult.None;
    }
}
