using Werecodent.CreateAndFake.Design.Tooling;
using Werecodent.CreateAndFake.Design.Types;
using Werecodent.CreateAndFake.FakerTool.Engine;
using Werecodent.CreateAndFake.FakerTool.Proxy;

namespace Werecodent.CreateAndFake.FakerTool.Handlers;

/// <summary>Handles faking the <see cref="IToolHint.SupportedTypes"/>.</summary>
internal interface IFakeHandler : ITypeSupporter
{
    /// <summary>Fakes an instance of the <see cref="ITypeSupporter.SupportedType"/>.</summary>
    /// <param name="interfaces">Extra interfaces to implement.</param>
    /// <param name="faker">Handles faking child values.</param>
    /// <returns>The faked instance.</returns>
    /// <inheritdoc cref="IFakeHint.TryToFake(Type,IEnumerable{Type},IFakerChainer)"/>
    IFaked FakeSupported(IEnumerable<Type> interfaces, IFakerChainer faker);
}
