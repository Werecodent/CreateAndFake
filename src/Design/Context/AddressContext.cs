using System.Globalization;
using Werecodent.CreateAndFake.Design.Data;
using Werecodent.CreateAndFake.Design.Randomization;

namespace Werecodent.CreateAndFake.Design.Context;

/// <summary>Bundled random values for an address.</summary>
public sealed class AddressContext : BaseDataContext
{
    /// <summary>Possible street suffixes.</summary>
    private static readonly string[] _StreetSuffixes = ["Road", "Street", "Way"];

    /// <summary>Address segment.</summary>
    private readonly string //.
        _streetPrefix,
        _streetSuffix;

    /// <summary>Details for the state to use.</summary>
    private readonly StateDetails _state;

    /// <summary>Identifying number for the street.</summary>
    public string StreetNumber { get; }

    /// <summary>Identifying name for the street.</summary>
    public string StreetName => $"{_streetPrefix} {_streetSuffix}";

    /// <summary>Full street name for the address.</summary>
    public string Street => $"{StreetNumber} {StreetName}";

    /// <summary>Address city.</summary>
    public string City => _state.Capitol;

    /// <summary>Full name of the state.</summary>
    public string State => _state.Name;

    /// <summary>Two-letter abbreviation for the state.</summary>
    public string StateAbbreviation => _state.Abbreviation;

    /// <summary>Address Zip code.</summary>
    public string ZipCode { get; }

    /// <inheritdoc/>
    public AddressContext(int seed)
        : base(seed)
    {
        SeededRandom gen = new(seed);

        _state = gen.NextItem(AddressData.States);
        _streetSuffix = gen.NextItem(_StreetSuffixes);
        _streetPrefix = gen.Next<bool>()
            ? gen.NextItem(AnimalData.Values)
            : gen.NextItem(MaterialData.Values);

        StreetNumber = gen.Next(1, 9999).ToString(CultureInfo.InvariantCulture);
        ZipCode = gen.Next(1, 99999).ToString("D5", CultureInfo.InvariantCulture);
    }
}
