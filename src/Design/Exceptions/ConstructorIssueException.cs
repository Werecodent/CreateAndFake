using System.Runtime.Serialization;
using Werecodent.CreateAndFake.Design.Types;

namespace Werecodent.CreateAndFake.Design.Exceptions;

/// <summary>
///     <see cref="Exception"/> <see cref="Type"/> when failing to fake
///     a <see cref="Type"/> using its default or specified constructor.
/// </summary>
[Serializable]
public sealed class ConstructorIssueException : CreateAndFakeException
{
    /// <inheritdoc cref="ConstructorIssueException"/>
    /// <remarks>Serialization constructor.</remarks>
    private ConstructorIssueException()
        : base() { }

    /// <param name="fakeType">Constructed fake <see cref="Type"/> for the <paramref name="parentType"/>.</param>
    /// <param name="parentType">The <see cref="Type"/> being faked.</param>
    /// <inheritdoc cref="ConstructorIssueException"/>
    /// <inheritdoc cref="CreateAndFakeException(string,Exception)"/>
    public ConstructorIssueException(Type fakeType, Type parentType, Exception innerException)
        : base(
            BuildMessage(
                $"Could not create fake for '{GenericConverter.ExpandName(parentType)}'"
                    + " due to issue with the default or specified constructor.",
                "Specify a constructor with args using 'FakerOptions.Initializer' or create a hint for the type.",
                GenericConverter.ExpandName(fakeType)
            ),
            innerException
        ) { }

    /// <inheritdoc/>
#if NET5_0_OR_GREATER
    [Obsolete("ISerializable has been disabled.", DiagnosticId = "SYSLIB0051")]
#endif
    private ConstructorIssueException(SerializationInfo info, StreamingContext context)
        : base(info, context) { }
}
