using Werecodent.CreateAndFake.FakerTool;
using Werecodent.CreateAndFake.RandomizerTool;

namespace Werecodent.CreateAndFake.Fluent.Tooling;

/// <inheritdoc/>
public sealed class TypeTools(Type source, IToolSet? tools) : ObjectTools<Type>(source, tools)
{
    /// <inheritdoc cref="IRandomizer.Create(Type,RandomizerMod)"/>
    public dynamic Create(RandomizerMod? optionConfiguration = null)
    {
        return Tools.Randomizer.Create(Source, optionConfiguration);
    }

    /// <inheritdoc cref="IRandomizer.CreateSized(int,Type,RandomizerMod)"/>
    public dynamic CreateSized(int size, RandomizerMod? optionConfiguration = null)
    {
        return Tools.Randomizer.CreateSized(size, Source, optionConfiguration);
    }

    /// <inheritdoc cref="IFaker.Mock(Type,IEnumerable{Type},FakerMod)"/>
    public dynamic Mock(FakerMod? optionConfiguration = null)
    {
        return Tools.Faker.Mock(Source, [], optionConfiguration).Dummy;
    }

    /// <inheritdoc cref="IFaker.Mock(Type,IEnumerable{Type},FakerMod)"/>
    public dynamic Mock(IEnumerable<Type> interfaces, FakerMod? optionConfiguration = null)
    {
        return Tools.Faker.Mock(Source, interfaces, optionConfiguration).Dummy;
    }

    /// <inheritdoc cref="IFaker.Stub(Type,IEnumerable{Type},FakerMod)"/>
    public dynamic Stub(FakerMod? optionConfiguration = null)
    {
        return Tools.Faker.Stub(Source, [], optionConfiguration).Dummy;
    }

    /// <inheritdoc cref="IFaker.Stub(Type,IEnumerable{Type},FakerMod)"/>
    public dynamic Stub(IEnumerable<Type> interfaces, FakerMod? optionConfiguration = null)
    {
        return Tools.Faker.Stub(Source, interfaces, optionConfiguration).Dummy;
    }
}
