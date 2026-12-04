using Werecodent.CreateAndFake.Design.Types;
using Werecodent.CreateAndFake.RandomizerTool.Engine;

namespace Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

/// <summary>Handles creation of a concrete <see cref="Type"/>.</summary>
/// <remarks>For optimized performance by keying off the <see cref="ITypeSupporter.SupportedType"/>.</remarks>
internal interface ICreateGenericHandler : ITypeSupporter
{
    /// <summary>Creates a random instance of the <see cref="ITypeSupporter.SupportedType"/>.</summary>
    /// <param name="type">Specific defined type being created.</param>
    /// <param name="randomizer">Handles randomizing supporting values.</param>
    /// <returns>The created instance.</returns>
    object? CreateSupported(Type type, IRandomizerChainer randomizer);
}
