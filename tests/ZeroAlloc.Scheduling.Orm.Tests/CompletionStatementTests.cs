namespace ZeroAlloc.Scheduling.Orm.Tests;

/// <summary>
/// Counts what completing a job sends to the database. A one-off job has no successor, so its
/// completion is one UPDATE: it does not read the row, payload included, first.
/// </summary>
public sealed class CompletionStatementTests
{
    [Fact]
    public async Task MarkSucceeded_ForAOneOffJob_SendsASingleStatement()
    {
        await using var fx = new SqliteFixture();
        await fx.MigrateAsync();
        var connection = new RecordingAsyncConnection(await fx.ConnectAsync());
        var store = new OrmJobStore(connection);
        await store.EnqueueAsync("Job.A", [1, 2, 3], DateTimeOffset.UtcNow.AddSeconds(-1), 3, null, default);
        var entry = (await store.FetchPendingAsync(1, default))[0];
        var before = connection.Commands.Count;

        await store.MarkSucceededAsync(entry.Id, null, null, 3, default);

        var sent = connection.Commands.Skip(before).ToList();
        sent.Should().ContainSingle().Which.Should().StartWith("UPDATE");
        (await store.FetchPendingAsync(10, default)).Should().BeEmpty("the job is completed and has no successor");
    }

    [Fact]
    public async Task MarkSucceeded_ForAJobThatDoesNotExist_SendsOneStatementAndThrowsNothing()
    {
        await using var fx = new SqliteFixture();
        await fx.MigrateAsync();
        var connection = new RecordingAsyncConnection(await fx.ConnectAsync());
        var store = new OrmJobStore(connection);

        await store.MarkSucceededAsync(JobId.New(), null, null, 3, default);

        connection.Commands.Should().ContainSingle().Which.Should().StartWith("UPDATE");
    }

    [Fact]
    public async Task MarkSucceeded_ForARecurringJob_StillReadsTheRowAndInsertsTheSuccessor()
    {
        await using var fx = new SqliteFixture();
        await fx.MigrateAsync();
        var connection = new RecordingAsyncConnection(await fx.ConnectAsync());
        var store = new OrmJobStore(connection);
        const string cron = "*/5 * * * *";
        await store.EnqueueAsync("Job.R", [7, 8], DateTimeOffset.UtcNow.AddSeconds(-1), 3, cron, default);
        var entry = (await store.FetchPendingAsync(1, default))[0];
        var before = connection.Commands.Count;

        await store.MarkSucceededAsync(entry.Id, DateTimeOffset.UtcNow.AddSeconds(-1), cron, 3, default);

        var sent = connection.Commands.Skip(before).ToList();
        sent.Should().HaveCount(3, "read the row, complete it, insert the successor");
        sent[0].Should().StartWith("SELECT");
        sent[1].Should().StartWith("UPDATE");
        sent[2].Should().StartWith("INSERT");
        var next = await store.FetchPendingAsync(10, default);
        next.Should().ContainSingle().Which.Payload.Should().Equal(7, 8);
    }
}
