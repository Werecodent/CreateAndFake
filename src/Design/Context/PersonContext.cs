using Werecodent.CreateAndFake.Design.Data;
using Werecodent.CreateAndFake.Design.Randomization;

namespace Werecodent.CreateAndFake.Design.Context;

/// <summary>Bundled random values for a person.</summary>
public sealed class PersonContext : BaseDataContext
{
    /// <summary>Number to use for data.</summary>
    private readonly string _favoriteNumber;

    /// <summary>First name for the person.</summary>
    public string FirstName { get; }

    /// <summary>Middle name for the person.</summary>
    public string MiddleName { get; }

    /// <summary>Last name for the person.</summary>
    public string LastName { get; }

    /// <summary>Nickname for the person.</summary>
    public string NickName => MiddleName;

    /// <summary>First and last name for the person.</summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>Initials for the person's name.</summary>
    public string Initials => $"{FirstName[0]}{MiddleName[0]}{LastName[0]}";

    /// <summary>Username for the person to use.</summary>
    public string UserName => $"{FirstName}{LastName[0]}{_favoriteNumber}";

    /// <summary>Email for the person to use.</summary>
    public string Email => $"{FirstName}{_favoriteNumber}@test.com";

    /// <inheritdoc/>
    public PersonContext(int seed)
        : base(seed)
    {
        SeededRandom gen = new(seed);

        _favoriteNumber = $"{gen.Next(0, 100)}";

        FirstName = gen.NextItem(NameData.Values);
        MiddleName = gen.NextItem(NameData.Values);
        LastName = gen.NextItem(NameData.Values);
    }
}
