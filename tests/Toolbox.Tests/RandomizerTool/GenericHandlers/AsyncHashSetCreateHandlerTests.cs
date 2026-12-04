using Werecodent.CreateAndFake.Design.Content;
using Werecodent.CreateAndFake.RandomizerTool.GenericHandlers;

namespace Werecodent.CreateAndFake.Tests.RandomizerTool.GenericHandlers;

public sealed class AsyncHashSetCreateHandlerTests() : AutoTester(typeof(AsyncHashSetCreateHandler))
{
    protected override TesterMod OptionConfiguration { get; } =
        opt => opt with { DisableParameterMutationTests = true };

    [Fact]
    internal static void AsyncHashSetCreateHandler_InternalOnly()
    {
        typeof(AsyncHashSetCreateHandler).IsPublic.Assert().Is(false);
    }

    [Theory, RandomData]
    internal static async Task CreateSupported_Empty([Size(0)] IAsyncSet<int> items)
    {
        IAsyncEnumerator<int> gen = items.GetAsyncEnumerator(TestContext.Current.CancellationToken);
        await using (gen)
        {
            (await gen.MoveNextAsync()).Assert().Is(false);
        }
    }

    [Theory, RandomData]
    internal static async Task CreateSupported_Repeatable(IAsyncSet<int> items)
    {
        List<int> first = [];
        await foreach (int item in items.WithCancellation(TestContext.Current.CancellationToken))
        {
            first.Add(item);
        }

        List<int> second = [];
        await foreach (int item in items.WithCancellation(TestContext.Current.CancellationToken))
        {
            second.Add(item);
        }

        first.Assert().Is(second);
    }

    [Theory, RandomData]
    internal static async Task CreateSupported_Cancel(IAsyncSet<int> items)
    {
        await items.GetAsyncEnumerator(TestContext.Current.CancellationToken).DisposeAsync();
    }

    [Theory, RandomData]
    internal static async Task CreateSupported_Interrupt([Size(5)] IAsyncSet<int> items)
    {
        await items.GetAsyncEnumerator(TestContext.Current.CancellationToken).DisposeAsync();

        int count = 0;
        await foreach (int item in items.WithCancellation(TestContext.Current.CancellationToken))
        {
            count++;
            if (count == 3)
            {
                break;
            }
        }

        count = 0;
        await foreach (int item in items.WithCancellation(TestContext.Current.CancellationToken))
        {
            count++;
        }
        count.Assert().Is(5);
    }

    [Theory, RandomData]
    internal static Task CreateSupported_LargeAsyncSetsValid([Size(100)] IAsyncSet<object> items)
    {
        return items.Assert().HasCountAsync(100, TestContext.Current.CancellationToken);
    }
}
