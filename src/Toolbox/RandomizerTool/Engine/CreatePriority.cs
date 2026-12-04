using Werecodent.CreateAndFake.Design.Tooling;
using Werecodent.CreateAndFake.RandomizerTool.Hints;

namespace Werecodent.CreateAndFake.RandomizerTool.Engine;

/// <summary>Priorities for <see cref="CreateHint"/>s.</summary>
public enum CreatePriority
{
    /// <summary>Priority for hints that won't automatically execute.</summary>
    /// <remarks>Such hints only work if given to the tool via <see cref="IToolOptions"/>.</remarks>
    Disabled = int.MinValue,

    /// <summary>Priority for custom hints that'll execute last.</summary>
    /// <remarks>Subtract from this priority for even lower priorities.</remarks>
    None = 0,

    /// <summary>Priority for <see cref="ObjectCreateHint"/>.</summary>
    ObjectHint = 1,

    /// <summary>Priority for <see cref="ByRefCreateHint"/>.</summary>
    ByRefHint = 2,

    /// <summary>Priority for <see cref="SubclassCreateHint"/>.</summary>
    SubclassHint = 3,

    /// <summary>Priority for <see cref="TaskCreateHint"/>.</summary>
    TaskHint = 4,

    /// <summary>Priority for <see cref="DelegateCreateHint"/>.</summary>
    DelegateHint = 5,

    /// <summary>Priority for <see cref="LegacyCollectionCreateHint"/>.</summary>
    LegacyCollectionHint = 6,

    /// <summary>Priority for <see cref="CollectionCreateHint"/>.</summary>
    CollectionHint = 7,

    /// <summary>Priority for <see cref="GenericHandlerCreateHint"/>.</summary>
    GenericHandlerHint = 8,

    /// <summary>Priority for <see cref="GenericCreateHint"/>.</summary>
    GenericHint = 9,

    /// <summary>Priority for <see cref="EnumCreateHint"/>.</summary>
    EnumHint = 10,

    /// <summary>Priority for <see cref="HandlerCreateHint"/>.</summary>
    HandlerHint = 11,

    /// <summary>Starting priority for custom hints that'll execute first.</summary>
    /// <remarks>Add to this priority for even higher priorities.</remarks>
    Highest = 12,
}
