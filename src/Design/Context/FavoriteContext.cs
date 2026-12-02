using Werecodent.CreateAndFake.Design.Data;
using Werecodent.CreateAndFake.Design.Randomization;

namespace Werecodent.CreateAndFake.Design.Context;

/// <summary>Bundled random item values.</summary>
public sealed class FavoriteContext : BaseDataContext
{
    /// <summary>Favorite animal.</summary>
    public string Animal { get; }

    /// <summary>Favorite material.</summary>
    public string Material { get; }

    /// <inheritdoc/>
    public FavoriteContext(int seed)
        : base(seed)
    {
        SeededRandom gen = new(seed);

        Animal = gen.NextItem(AnimalData.Values);
        Material = gen.NextItem(MaterialData.Values);
    }
}
