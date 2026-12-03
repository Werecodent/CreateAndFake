using Werecodent.CreateAndFake.Design;
using Werecodent.CreateAndFake.FakerTool.Engine;
using Werecodent.CreateAndFake.FakerTool.Proxy;

namespace Werecodent.CreateAndFake.FakerTool.Handlers;

/// <summary>Handles faking by setting the constructor for <typeparamref name="T"/>.</summary>
/// <param name="constructorSetup">Sets up the constructor with args for the fake to use.</param>
/// <typeparam name="T"><see cref="Type"/> to be faked.</typeparam>
internal sealed class ConstructFakeHandler<T>(Func<IFakerChainer, FakeInitializer> constructorSetup)
    : IFakeHandler
{
    /// <inheritdoc/>
    public Type? SupportedType { get; } = typeof(T);

    /// <inheritdoc/>
    public IFaked FakeSupported(IEnumerable<Type> interfaces, IFakerChainer faker)
    {
        ArgumentGuard.ThrowIfNull(constructorSetup, faker);

        return faker.CreateFake<T>(interfaces, opt =>
            opt with
            {
                Initializer = constructorSetup(faker),
            }
        );
    }
}
