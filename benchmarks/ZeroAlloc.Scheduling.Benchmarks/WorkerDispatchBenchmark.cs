using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Microsoft.Extensions.DependencyInjection;
using ZeroAlloc.Scheduling;
using ZeroAlloc.Serialisation;

namespace ZeroAlloc.Scheduling.Benchmarks;

// Measures the path a job really takes once the store has handed it over, as an application wires
// it: AddSerializerDispatcher() + AddScheduling() + the generated AddReportJob(). JobExecuteBenchmark
// only times IJob.ExecuteAsync on a ready-made job; these three add, in order:
//
//   GeneratedExecutor   the generator-emitted IJobTypeExecutor: DispatchingJobSerializer
//                       deserializes the payload, then the job runs.
//   WorkerProcessEntry  the worker's per-job path around it: executor lookup, the JobContext,
//                       the activity and metrics, MarkSucceededAsync and, for a recurring job,
//                       the next cron occurrence.
//   WorkerProcessBatch  one poll: the service scope, resolving the store, FetchPendingAsync and
//                       one job through WorkerProcessEntry.
//
// Each step has a hand-written Baseline in its own category, so a same-run ratio shows what the
// worker adds over the plain code an application would write without it: deserialize and run the
// job, then mark it succeeded, then fetch, run and mark a batch from the same store. The baselines
// do no telemetry, no retry or failure handling and no cron arithmetic, which is the worker's job.
//
// The store replays one claimed entry and does no work of its own, so the numbers are the
// scheduler's cost alone; a real store adds its I/O on top. No meter or activity listener is
// attached, as in an application that has not enabled telemetry.
[MemoryDiagnoser]
[SimpleJob]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class WorkerDispatchBenchmark
{
    private const string Executor = "Executor";
    private const string Entry = "Entry";
    private const string Batch = "Batch";

    private ServiceProvider _services = null!;
    private SchedulingWorkerService _worker = null!;
    private ReplayJobStore _store = null!;
    private IJobTypeExecutor _executor = null!;
    private IJobSerializer _serializer = null!;
    private JobEntry _entry = null!;
    private JobContext _ctx = null!;

    [Params(false, true)]
    public bool Recurring { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var services = new ServiceCollection();
        services.AddSerializerDispatcher();
        services.AddScheduling().AddReportJob();
        services.AddSingleton<ReplayJobStore>();
        services.AddSingleton<IJobStore>(sp => sp.GetRequiredService<ReplayJobStore>());
        _services = services.BuildServiceProvider();

        _serializer = _services.GetRequiredService<IJobSerializer>();
        var payload = _serializer.Serialize(new ReportJob { ReportId = 42 });
        _executor = _services.GetServices<IJobTypeExecutor>().Single();
        _entry = new JobEntry
        {
            Id = JobId.New(),
            TypeName = _executor.TypeName,
            Payload = payload,
            Status = JobStatus.Running,
            Attempts = 0,
            MaxAttempts = 3,
            ScheduledAt = DateTimeOffset.UtcNow,
            CronExpression = Recurring ? "*/5 * * * *" : null,
        };
        _store = _services.GetRequiredService<ReplayJobStore>();
        _store.Entries = [_entry];
        _worker = _services.GetRequiredService<SchedulingWorkerService>();
        _ctx = new JobContext
        {
            JobId = _entry.Id,
            Attempt = 1,
            ScheduledAt = _entry.ScheduledAt,
            Services = _services,
        };
    }

    [GlobalCleanup]
    public void Cleanup() => _services.Dispose();

    [Benchmark(Baseline = true, Description = "Hand-written: deserialize and run")]
    [BenchmarkCategory(Executor)]
    public ValueTask HandWrittenExecute()
        => _serializer.Deserialize<ReportJob>(_entry.Payload).ExecuteAsync(_ctx, CancellationToken.None);

    [Benchmark]
    [BenchmarkCategory(Executor)]
    public ValueTask GeneratedExecutor() => _executor.ExecuteAsync(_entry.Payload, _ctx, CancellationToken.None);

    [Benchmark(Baseline = true, Description = "Hand-written: run and mark succeeded")]
    [BenchmarkCategory(Entry)]
    public async Task HandWrittenEntry()
    {
        await _serializer.Deserialize<ReportJob>(_entry.Payload).ExecuteAsync(_ctx, CancellationToken.None).ConfigureAwait(false);
        await _store.MarkSucceededAsync(_entry.Id, null, _entry.CronExpression, _entry.MaxAttempts, CancellationToken.None).ConfigureAwait(false);
    }

    [Benchmark]
    [BenchmarkCategory(Entry)]
    public Task WorkerProcessEntry() => _worker.ProcessEntryAsync(_store, _entry, _services, CancellationToken.None);

    [Benchmark(Baseline = true, Description = "Hand-written: fetch, run, mark")]
    [BenchmarkCategory(Batch)]
    public async Task HandWrittenBatch()
    {
        var entries = await _store.FetchPendingAsync(10, CancellationToken.None).ConfigureAwait(false);
        foreach (var entry in entries)
        {
            await _serializer.Deserialize<ReportJob>(entry.Payload).ExecuteAsync(_ctx, CancellationToken.None).ConfigureAwait(false);
            await _store.MarkSucceededAsync(entry.Id, null, entry.CronExpression, entry.MaxAttempts, CancellationToken.None).ConfigureAwait(false);
        }
    }

    [Benchmark]
    [BenchmarkCategory(Batch)]
    public Task WorkerProcessBatch() => _worker.ProcessBatchAsync(CancellationToken.None);
}

[Job(MaxAttempts = 3)]
[ZeroAllocSerializable(SerializationFormat.SystemTextJson)]
public sealed class ReportJob : IJob
{
    public int ReportId { get; init; }

    public ValueTask ExecuteAsync(JobContext ctx, CancellationToken ct) => ValueTask.CompletedTask;
}

[JsonSerializable(typeof(ReportJob))]
internal sealed partial class ReportJobJsonContext : JsonSerializerContext;

// Hands the same claimed entry to every poll and accepts every state change without doing
// anything, so the benchmark measures the worker and not a store.
internal sealed class ReplayJobStore : IJobStore
{
    public IReadOnlyList<JobEntry> Entries { get; set; } = [];

    public ValueTask EnqueueAsync(string typeName, byte[] payload, DateTimeOffset scheduledAt, int maxAttempts, string? cronExpression, CancellationToken ct)
        => ValueTask.CompletedTask;

    public ValueTask<IReadOnlyList<JobEntry>> FetchPendingAsync(int batchSize, CancellationToken ct)
        => new(Entries);

    public ValueTask MarkSucceededAsync(JobId id, DateTimeOffset? nextRunAt, string? cronExpression, int maxAttempts, CancellationToken ct)
        => ValueTask.CompletedTask;

    public ValueTask MarkFailedAsync(JobId id, int attempts, DateTimeOffset nextRetryAt, CancellationToken ct)
        => ValueTask.CompletedTask;

    public ValueTask DeadLetterAsync(JobId id, string error, CancellationToken ct)
        => ValueTask.CompletedTask;

    public ValueTask UpsertRecurringAsync(string typeName, byte[] payload, DateTimeOffset scheduledAt, string? cronExpression, int maxAttempts, CancellationToken ct)
        => ValueTask.CompletedTask;
}
