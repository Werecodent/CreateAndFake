using System.Reflection;
using Werecodent.CreateAndFake.Design.Types;

namespace Werecodent.CreateAndFake.DuplicatorTool.Handlers;

/// <summary>Holds a collection of related handlers.</summary>
internal static class ReflectionCopyHandlers
{
    /// <summary>The collection of related handlers.</summary>
    internal static IEnumerable<ICopyHandler> Handlers { get; } =
        RuntimeDetails
            .RuntimeTypes.Select(t => new RefCopyHandler(t))
            .Concat([new RefCopyHandler(typeof(AssemblyName))]);
}
