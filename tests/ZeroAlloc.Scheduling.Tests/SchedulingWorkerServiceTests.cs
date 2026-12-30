using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ZeroAlloc.Scheduling.InMemory;

namespace ZeroAlloc.Scheduling.Tests;

public sealed class SchedulingWorkerServiceTests
{
    [Fact]
    public async Task Worker_ExecutesPendingJob_AndMarksSucceeded()
    {
        var store = new InMemoryJobStore();
        bool executed = false;

        var executor = new FakeExecutor("TestJob", (_, _) =>
        {
            executed = true;
            return ValueTask.CompletedTask;
        });

        var services = new ServiceCollection()
            .AddSingleton<IJobStore>(store)
            .AddSingleton<IJobTypeExecutor>(executor)
            .AddScheduling(o => o.PollingInterval = TimeSpan.FromMilliseconds(50))
            .Services.BuildServiceProvider();

        await store.EnqueueAsync("TestJob", [], DateTimeOffset.UtcNow, 3, null, CancellationToken.None);

        var worker = services.GetRequiredService<SchedulingWorkerService>();
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await worker.StartAsync(cts.Token);
        await WaitForStatusAsync(store, JobStatus.Succeeded);
        await worker.StopAsync(CancellationToken.None);

        executed.Should().BeTrue();
        store.AllEntries.Should().ContainSingle(e => e.Status == JobStatus.Succeeded);
    }

    [Fact]
    public async Task Worker_OnExecutorFailure_DeadLettersAfterMaxAttempts()
    {
        var store = new InMemoryJobStore();
        int callCount = 0;

        var executor = new FakeExecutor("FailJob", (_, _) =>
        {
            callCount++;
            throw new InvalidOperationException("simulated failure");
        });

        var services = new ServiceCollection()
            .AddSingleton<IJobStore>(store)
            .AddSingleton<IJobTypeExecutor>(executor)
            .AddScheduling(o =>
            {
                o.PollingInterval = TimeSpan.FromMilliseconds(50);
                o.RetryBaseDelay = TimeSpan.FromMilliseconds(1);
                o.DefaultMaxAttempts = 3;
            })
            .Services.BuildServiceProvider();

        await store.EnqueueAsync("FailJob", [], DateTimeOffset.UtcNow, 3, null, CancellationToken.None);

        var worker = services.GetRequiredService<SchedulingWorkerService>();
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await worker.StartAsync(cts.Token);

        await WaitForStatusAsync(store, JobStatus.DeadLetter);
        await worker.StopAsync(CancellationToken.None);

        store.AllEntries.Should().ContainSingle(e => e.Status == JobStatus.DeadLetter);
        callCount.Should().Be(3);
    }

    // A fixed delay is too short on a loaded runner, so poll until the worker has written the
    // status. On timeout this returns, and the assertions that follow report the state.
    private static async Task WaitForStatusAsync(InMemoryJobStore store, JobStatus status)
    {
        var deadline = DateTime.UtcNow.AddSeconds(20);
        while (!HasStatus(store, status) && DateTime.UtcNow < deadline)
            await Task.Delay(20, CancellationToken.None).ConfigureAwait(false);
    }

    private static bool HasStatus(InMemoryJobStore store, JobStatus status)
    {
        foreach (var entry in store.AllEntries)
        {
            if (entry.Status == status) return true;
        }
        return false;
    }

    private sealed class FakeExecutor : IJobTypeExecutor
    {
        private readonly Func<byte[], JobContext, ValueTask> _fn;
        public FakeExecutor(string typeName, Func<byte[], JobContext, ValueTask> fn)
        {
            TypeName = typeName;
            _fn = fn;
        }
        public string TypeName { get; }
        public int MaxAttempts => 0;
        public ValueTask ExecuteAsync(byte[] payload, JobContext ctx, CancellationToken ct)
            => _fn(payload, ctx);
    }
}
