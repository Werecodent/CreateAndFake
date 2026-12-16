namespace Werecodent.CreateAndFake.IssueReplication.Tests;

public static class Issue134Tests
{
    [Fact]
    internal static async Task Issue134_CountsInAsyncContext()
    {
        await Task.CompletedTask;
        "They were a hero.".Assert().Contains(2, "he");
    }
}
