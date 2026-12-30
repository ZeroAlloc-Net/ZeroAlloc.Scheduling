using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ZeroAlloc.Scheduling.EfCore.Tests;

/// <summary>
/// Counts what completing a job sends to the database. A one-off job's completion is one UPDATE,
/// which is atomic, so it needs no transaction: BEGIN and COMMIT were two extra round trips per
/// succeeded job. A recurring job still inserts its successor in the same transaction as the
/// completion.
/// </summary>
public sealed class CompletionStatementTests : IDisposable
{
    private readonly string _file = Path.GetTempFileName();
    private readonly Recorder _recorder = new();
    private readonly SchedulingDbContext _db;
    private readonly EfCoreJobStore _store;

    public CompletionStatementTests()
    {
        var options = new DbContextOptionsBuilder<SchedulingDbContext>()
            .UseSqlite($"Data Source={_file}")
            .AddInterceptors(_recorder, _recorder.Transactions)
            .Options;
        _db = new SchedulingDbContext(options);
        _db.Database.EnsureCreated();
        _store = new EfCoreJobStore(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        File.Delete(_file);
    }

    [Fact]
    public async Task MarkSucceeded_ForAOneOffJob_SendsASingleUpdate_WithNoTransaction()
    {
        await _store.EnqueueAsync("MyJob", [1], DateTimeOffset.UtcNow, 3, null, default);
        var entry = (await _store.FetchPendingAsync(1, default))[0];
        _recorder.Clear();

        await _store.MarkSucceededAsync(entry.Id, null, null, 3, default);

        _recorder.Commands.Should().ContainSingle().Which.Sql.Should().StartWith("UPDATE");
        _recorder.Transactions.Begun.Should().Be(0);
        _recorder.Transactions.Committed.Should().Be(0);
        (await _db.Jobs.AsNoTracking().SingleAsync()).Status.Should().Be(JobStatus.Succeeded);
    }

    [Fact]
    public async Task MarkSucceeded_ForAJobThatLostItsClaim_StillAddsNoSuccessorAndSendsOneUpdate()
    {
        await _store.EnqueueAsync("MyJob", [1], DateTimeOffset.UtcNow, 3, null, default);
        var entry = (await _store.FetchPendingAsync(1, default))[0];
        await _store.MarkSucceededAsync(entry.Id, null, null, 3, default);
        _recorder.Clear();

        await _store.MarkSucceededAsync(entry.Id, null, null, 3, default);

        _recorder.Commands.Should().ContainSingle();
        (await _db.Jobs.AsNoTracking().CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task MarkSucceeded_ForARecurringJob_StillCompletesAndInsertsTheSuccessorInOneTransaction()
    {
        const string cron = "*/5 * * * *";
        await _store.EnqueueAsync("MyJob", [7, 8], DateTimeOffset.UtcNow, 3, cron, default);
        var entry = (await _store.FetchPendingAsync(1, default))[0];
        _recorder.Clear();
        var next = DateTimeOffset.UtcNow.AddMinutes(5);

        await _store.MarkSucceededAsync(entry.Id, next, cron, 3, default);

        _recorder.Transactions.Begun.Should().Be(1);
        _recorder.Transactions.Committed.Should().Be(1);
        _recorder.Commands.Should().HaveCountGreaterThan(1);
        _recorder.Commands.Should().OnlyContain(c => c.InTransaction, "the completion and the successor commit together");
        var rows = await _db.Jobs.AsNoTracking().OrderBy(j => j.ScheduledAt).ToListAsync();
        rows.Should().HaveCount(2);
        rows[0].Status.Should().Be(JobStatus.Succeeded);
        rows[1].Status.Should().Be(JobStatus.Pending);
        rows[1].Payload.Should().Equal([7, 8]);
    }

    private sealed class Recorder : DbCommandInterceptor
    {
        public List<(string Sql, bool InTransaction)> Commands { get; } = [];

        public TransactionCounter Transactions { get; } = new();

        public void Clear()
        {
            Commands.Clear();
            Transactions.Begun = 0;
            Transactions.Committed = 0;
        }

        public override InterceptionResult<int> NonQueryExecuting(
            DbCommand command, CommandEventData eventData, InterceptionResult<int> result)
        {
            Commands.Add((command.CommandText, command.Transaction is not null));
            return result;
        }

        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            Commands.Add((command.CommandText, command.Transaction is not null));
            return new(result);
        }

        public override InterceptionResult<DbDataReader> ReaderExecuting(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
        {
            Commands.Add((command.CommandText, command.Transaction is not null));
            return result;
        }

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            Commands.Add((command.CommandText, command.Transaction is not null));
            return new(result);
        }
    }

    private sealed class TransactionCounter : DbTransactionInterceptor
    {
        public int Begun { get; set; }

        public int Committed { get; set; }

        public override ValueTask<InterceptionResult<DbTransaction>> TransactionStartingAsync(
            DbConnection connection, TransactionStartingEventData eventData, InterceptionResult<DbTransaction> result, CancellationToken cancellationToken = default)
        {
            Begun++;
            return new(result);
        }

        public override InterceptionResult<DbTransaction> TransactionStarting(
            DbConnection connection, TransactionStartingEventData eventData, InterceptionResult<DbTransaction> result)
        {
            Begun++;
            return result;
        }

        public override ValueTask<InterceptionResult> TransactionCommittingAsync(
            DbTransaction transaction, TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
        {
            Committed++;
            return new(result);
        }

        public override InterceptionResult TransactionCommitting(
            DbTransaction transaction, TransactionEventData eventData, InterceptionResult result)
        {
            Committed++;
            return result;
        }
    }
}
