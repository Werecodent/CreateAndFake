using System.Collections;
using System.Threading.Tasks.Sources;
using Werecodent.CreateAndFake.Design.Comparisons;
using Werecodent.CreateAndFake.Design.Content;
using Werecodent.CreateAndFake.Design.Types;
using Werecodent.CreateAndFake.FakerTool;
using Werecodent.CreateAndFake.RandomizerTool.Hints;
using Werecodent.CreateAndFake.Samples.ErrorCases;
using Werecodent.CreateAndFake.Samples.Scenarios;
using Werecodent.CreateAndFake.Tests.FakerTool.TestSamples;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.Hints;

public sealed class GenericHandlerCreateHintTests : CreateHintTestBase<GenericHandlerCreateHint>
{
    private static readonly Type[] _ItemTypes =
    [
        typeof(string),
        typeof(object),
        typeof(int),
        typeof(double),
        typeof(KeyValuePair<string, int>),
    ];

    private static readonly Type[] _ValidTypes =
    [
        .. new Type[]
        {
            typeof(AsyncHashSet<>),
            typeof(IAsyncSet<>),
            typeof(IAsyncEnumerable<>),
            typeof(AsyncList<>),
            typeof(IAsyncEqualityComparer<>),
            typeof(IEqualityComparer<>),
            typeof(Fake<object>),
            typeof(Fake<OutSample>),
            typeof(Fake<GenericSample<string>>),
            typeof(Injected<FakeHolderSample>),
            typeof(Injected<InjectSample>),
            typeof(Injected<InjectMockSample>),
            typeof(Injected<MismatchDataSample>),
            typeof(Injected<StructSample>),
            typeof(Lazy<>),
            typeof(ValueTask<DataSample>?),
            MakeDefined(typeof(Span<>)),
            MakeDefined(typeof(ReadOnlySpan<>)),
            typeof(ValueTask<DataHolderSample>),
            typeof(ValueTask<>),
            typeof(SingleCallValueTaskSource<>),
            typeof(IValueTaskSource<>),
        }.Select(MakeDefined),
    ];

    private static readonly Type[] _InvalidTypes =
    [
        typeof(IEnumerable),
        typeof(IEnumerable<>),
        typeof(IEnumerable<object>),
        typeof(DataHolderSample),
        typeof(IUnimplementedSample),
    ];

    public GenericHandlerCreateHintTests()
        : base(_ValidTypes, _InvalidTypes) { }

    private static Type MakeDefined(Type type)
    {
        if (type.IsGenericTypeDefinition)
        {
            return type.MakeGenericType([
                .. type.GetGenericArguments().Select(_ => Tools.Gen.NextItem(_ItemTypes)),
            ]);
        }
        else
        {
            return type;
        }
    }

    [Fact]
    internal void Debug_GenericHandlerCreateHint_SupportedTypes()
    {
        TestInstance
            .SupportedTypes.OrderBy(t => t.Name)
            .Select(GenericConverter.ExpandName)
            .Assert()
            .Debug();
    }
}
