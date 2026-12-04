using System.Collections.Immutable;

namespace Werecodent.CreateAndFake.Design.Data;

/// <summary>Provides a pool of materials.</summary>
internal static class MaterialData
{
    /// <summary>Possible materials for randomization.</summary>
    public static ImmutableArray<string> Values { get; } =
    [
        // A
        "Agate",
        "Aluminium",
        "Amber",
        "Amethyst",
        // B
        "Brass",
        "Bronze",
        // C
        "Citrine",
        "Copper",
        "Coral",
        // D
        "Diamond",
        // E
        "Emerald",
        // F
        "Feather",
        "Fur",
        // G
        "Garnet",
        "Gem",
        "Gold",
        // H
        // I
        "Iron",
        // J
        // K
        // L
        "Lead",
        "Leather",
        // M
        "Mercury",
        "Moonstone",
        // N
        "Nickel",
        // O
        "Oak",
        "Onyx",
        "Opal",
        // P
        "Pearl",
        "Platinum",
        // Q
        "Quartz",
        // R
        "Ruby",
        // S
        "Sapphire",
        "Silver",
        "Steel",
        "Sunstone",
        // T
        "Tin",
        "Titanium",
        "Topaz",
        "Tungsten",
        // U
        "Uranium",
        // V
        // W
        "Wood",
        // X
        // Y
        // Z
        "Zinc",
        "Zircon",
    ];
}
