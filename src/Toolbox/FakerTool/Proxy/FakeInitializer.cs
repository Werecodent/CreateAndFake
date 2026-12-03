using System.Collections.Immutable;
using System.Reflection;

namespace Werecodent.CreateAndFake.FakerTool.Proxy;

/// <summary>Provides data for constructing fakes.</summary>
public sealed class FakeInitializer
{
    /// <summary>Constructor on the base class to use when creating the fake.</summary>
    public required ConstructorInfo Constructor { get; init; }

    /// <summary>Arguments to pass to the <see cref="Constructor"/>.</summary>
    public required ImmutableArray<object> Args { get; init; }
}
