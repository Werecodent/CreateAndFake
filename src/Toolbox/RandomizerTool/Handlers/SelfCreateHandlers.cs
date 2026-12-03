using System.Collections.Frozen;
using Werecodent.CreateAndFake.AsserterTool;
using Werecodent.CreateAndFake.Design.Content;
using Werecodent.CreateAndFake.Design.Randomization;
using Werecodent.CreateAndFake.Design.Reiteration;
using Werecodent.CreateAndFake.DuplicatorTool;
using Werecodent.CreateAndFake.ExtractorTool;
using Werecodent.CreateAndFake.FakerTool;
using Werecodent.CreateAndFake.FakerTool.Proxy;
using Werecodent.CreateAndFake.MutatorTool;
using Werecodent.CreateAndFake.RandomizerTool.Engine;
using Werecodent.CreateAndFake.RandomizerTool.Hints;
using Werecodent.CreateAndFake.RunnerTool;
using Werecodent.CreateAndFake.TesterTool;
using Werecodent.CreateAndFake.ValuerTool;

namespace Werecodent.CreateAndFake.RandomizerTool.Handlers;

/// <summary>Holds a collection of related handlers.</summary>
internal static class SelfCreateHandlers
{
    /// <summary>Generates randomized instances by properties.</summary>
    private static readonly ObjectCreateHint _SubHint = new();

    /// <summary>Supported types and the methods used to generate them.</summary>
    internal static IEnumerable<ICreateHandler> Handlers { get; } =
    [
        new FactoryCreateHandler<SingleCallValueTaskSource>(rand => new SingleCallValueTaskSource(
            rand.Create<Guid>()
        )),
        new FactoryCreateHandler<ContentMap>(rand => new ContentMap(
            new HashSet<object>(rand.Create<IEnumerable<object>>(), rand.Options.Valuer),
            rand.Create<ExtractorOptions>()
        )),
        new FactoryCreateHandler<IFaked>(rand => (IFaked)rand.Options.Faker.Stub<object>().Dummy),
        new FactoryCreateHandler<ToolSet>(rand =>
            ToolSet.CreateViaSeed(rand.Options.Gen.Next<int>())
        ),
        new FactoryCreateHandler<SeededRandom>(rand => new SeededRandom(
            rand.Options.Gen.Next(7000, 8000),
            !rand.Options.Design.GenerateSpecialCaseValues,
            rand.Options.Gen.Next<int>()
        )),
        new FactoryCreateHandler<Limiter>(rand =>
            rand.Options.Gen.NextItem([Limiter.Few, Limiter.Dozen, Limiter.Score])
        ),
        new FactoryCreateHandler<IAsserter>(rand => rand.Create<IToolSet>().Asserter),
        new FactoryCreateHandler<IDuplicator>(rand => rand.Create<IToolSet>().Duplicator),
        new FactoryCreateHandler<IExtractor>(rand => rand.Create<IToolSet>().Extractor),
        new FactoryCreateHandler<IMutator>(rand => rand.Create<IToolSet>().Mutator),
        new FactoryCreateHandler<IRandomizer>(rand => rand.Create<IToolSet>().Randomizer),
        new FactoryCreateHandler<IRunner>(rand => rand.Create<IToolSet>().Runner),
        new FactoryCreateHandler<ITester>(rand => rand.Create<IToolSet>().Tester),
        new FactoryCreateHandler<IValuer>(rand => rand.Create<IToolSet>().Valuer),
        new FactoryCreateHandler<ConfiguredDesignOptions>(rand =>
            CreateRandomOptionsBase<ConfiguredDesignOptions>(rand) with
            {
                Seed = null,
                IterationLimit = rand.Options.Gen.Next(2900, 2960),
            }
        ),
        new FactoryCreateHandler<AsserterOptions>(rand =>
            CreateRandomOptionsBase<AsserterOptions>(rand) with
            {
                DisableCatchingForThrowAsserts = false,
            }
        ),
        new FactoryCreateHandler<DuplicatorOptions>(rand =>
            CreateRandomOptionsBase<DuplicatorOptions>(rand) with
            {
                Hints = [],
                NestedOptions = null,
                IncludeFoundHints = false,
                IncludeFrameworkHints = true,
                MaxRecursionDepth = rand.Options.Gen.Next(18, 22),
            }
        ),
        new FactoryCreateHandler<ExtractorOptions>(rand =>
            CreateRandomOptionsBase<ExtractorOptions>(rand) with
            {
                Hints = [],
                NestedOptions = null,
                IncludeFoundHints = false,
                IncludeFrameworkHints = true,
                ExtractPrivateMembers = false,
                MaxRecursionDepth = rand.Options.Gen.Next(18, 22),
                IgnoredTypesForUniques = [typeof(bool), typeof(byte), typeof(char)],
            }
        ),
        new FactoryCreateHandler<FakerOptions>(rand =>
            CreateRandomOptionsBase<FakerOptions>(rand) with
            {
                Hints = [],
                Initializer = null,
                NestedOptions = null,
                IncludeFoundHints = false,
                FakeDefaultGenerator = null,
                IncludeFrameworkHints = true,
                MaxRecursionDepth = rand.Options.Gen.Next(18, 22),
            }
        ),
        new FactoryCreateHandler<MutatorOptions>(rand =>
            CreateRandomOptionsBase<MutatorOptions>(rand) with
            {
                Hints = [],
                NestedOptions = null,
                IncludeFoundHints = false,
                IncludeFrameworkHints = true,
                MaxRecursionDepth = rand.Options.Gen.Next(18, 22),
                MaxAttemptsForModify = rand.Options.Gen.Next(8, 14),
                MaxAttemptsForMutatingSets = rand.Options.Gen.Next(5, 9),
            }
        ),
        new FactoryCreateHandler<RandomizerOptions>(rand =>
            CreateRandomOptionsBase<RandomizerOptions>(rand) with
            {
                Hints = [],
                NestedOptions = null,
                IncludeFoundHints = false,
                IncludeFrameworkHints = true,
                MaxRecursionDepth = rand.Options.Gen.Next(18, 22),
                CollectionMinSize = rand.Options.Gen.Next(0, 2),
                CollectionMaxSize = rand.Options.Gen.Next(1, 4),
                StringMinSize = rand.Options.Gen.Next(0, 3),
                StringMaxSize = rand.Options.Gen.Next(2, 9),
                FinalCondition = null,
                CreateCollectionAttemptLimit = rand.Options.Gen.NextItem([
                    Limiter.Dozen,
                    Limiter.Score,
                ]),
                StringCharacterSet = FrozenSet.ToFrozenSet(
                    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890"
                ),
            }
        ),
        new FactoryCreateHandler<RunnerOptions>(rand =>
            CreateRandomOptionsBase<RunnerOptions>(rand) with
            {
                RunTimeout = rand.Options.Gen.Next(new TimeSpan(0, 0, 20), new TimeSpan(0, 0, 25)),
                InjectionValues = [],
                MethodsToIgnore =
                [
                    "Close",
                    "Dispose",
                    "Finalize",
                    "DisposeAsync",
                    "PrintMembers",
                    "GetObjectData",
                ],
            }
        ),
        new FactoryCreateHandler<TesterOptions>(rand =>
            CreateRandomOptionsBase<TesterOptions>(rand) with
            {
                IgnoreObsoleteMethods = true,
                InjectionValues = [],
                MethodsToIgnore =
                [
                    "Close",
                    "Dispose",
                    "Finalize",
                    "DisposeAsync",
                    "PrintMembers",
                    "GetObjectData",
                ],
            }
        ),
        new FactoryCreateHandler<ValuerOptions>(rand =>
            CreateRandomOptionsBase<ValuerOptions>(rand) with
            {
                Hints = [],
                NestedOptions = null,
                IncludeFoundHints = false,
                IncludeFrameworkHints = true,
                MaxRecursionDepth = rand.Options.Gen.Next(18, 22),
                AsyncTimeout = rand.Options.Gen.Next(new TimeSpan(0, 0, 50), new TimeSpan(0, 1, 0)),
            }
        ),
        new FactoryCreateHandler<AsserterMod>(rand => _ => rand.Create<AsserterOptions>()),
        new FactoryCreateHandler<DuplicatorMod>(rand => _ => rand.Create<DuplicatorOptions>()),
        new FactoryCreateHandler<ExtractorMod>(rand => _ => rand.Create<ExtractorOptions>()),
        new FactoryCreateHandler<FakerMod>(rand => _ => rand.Create<FakerOptions>()),
        new FactoryCreateHandler<MutatorMod>(rand => _ => rand.Create<MutatorOptions>()),
        new FactoryCreateHandler<RandomizerMod>(rand => _ => rand.Create<RandomizerOptions>()),
        new FactoryCreateHandler<RunnerMod>(rand => _ => rand.Create<RunnerOptions>()),
        new FactoryCreateHandler<TesterMod>(rand => _ => rand.Create<TesterOptions>()),
        new FactoryCreateHandler<ValuerMod>(rand => _ => rand.Create<ValuerOptions>()),
        new FactoryCreateHandler<PlainAsyncDisposable>(rand => new PlainAsyncDisposable(
            rand.Create<string>()
        )),
    ];

    /// <summary>Populates the options with purely random values.</summary>
    /// <typeparam name="T">Options <see cref="Type"/> to create.</typeparam>
    /// <param name="randomizer">Handles randomizing child values.</param>
    /// <returns>The created options.</returns>
    private static T CreateRandomOptionsBase<T>(IRandomizerChainer randomizer)
    {
        return (T)_SubHint.TryToCreate(typeof(T), randomizer).Data!;
    }
}
