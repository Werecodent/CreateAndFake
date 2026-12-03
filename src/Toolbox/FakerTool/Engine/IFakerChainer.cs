using Werecodent.CreateAndFake.Design.Tooling;
using Werecodent.CreateAndFake.FakerTool.Proxy;

namespace Werecodent.CreateAndFake.FakerTool.Engine;

/// <summary>Provides a callback into <see cref="IFaker"/> to fake child values.</summary>
public interface IFakerChainer : IFaker, IToolChainer<FakerOptions, IFakeHint>
{
    /// <param name="optionConfiguration">Modifications of this tool's options to apply for this call.</param>
    /// <inheritdoc cref="Subclasser.Create(Type,FakerOptions,IEnumerable{Type})"/>
    IFaked CreateFake<T>(IEnumerable<Type> interfaces, FakerMod? optionConfiguration = null);

    /// <param name="optionConfiguration">Modifications of this tool's options to apply for this call.</param>
    /// <inheritdoc cref="Subclasser.Create(Type,FakerOptions,IEnumerable{Type})"/>
    IFaked CreateFake(
        Type parent,
        IEnumerable<Type> interfaces,
        FakerMod? optionConfiguration = null
    );
}
