using System.Threading.Tasks.Sources;
using Microsoft.Extensions.DependencyInjection;
using ZeroAlloc.Mediator;
using ZeroAlloc.Scheduling.InMemory;
using ZeroAlloc.Scheduling.Mediator;
using ZeroAlloc.TestHelpers;

namespace ZeroAlloc.Scheduling.Tests;

/// <summary>
/// The executor the generator emits for a job with state forwards the job's own task. It was an
/// <c>async</c> method that only awaited the job, which boxed a state machine on every run of a job
/// whose <c>ExecuteAsync</c> had not finished by the time it returned, so every job that awaits I/O.
/// A failure before the job returns a task still reaches the caller through the returned task, as it
/// did with the async method.
/// </summary>
/// <remarks>
/// In the non-parallel collection: the job's pending task and throw switch are static, and the
/// allocation gate waits for tiered compilation to settle.
/// </remarks>
[Collection(WorkerAllocationCollection.Name)]
public sealed class GeneratedExecutorAllocationTests : IDisposable
{
    private const int Calls = 1_000;

    private readonly ServiceProvider _provider;
    private readonly IJobTypeExecutor _executor;
    private readonly JobContext _ctx;
    private readonly byte[] _payload = [1];

    public GeneratedExecutorAllocationTests()
    {
        PendingRun.Pending = new(TaskCreationOptions.RunContinuationsAsynchronously);
        PendingRun.ThrowOnRun = null;
        var services = new ServiceCollection();
        services.AddSingleton<IJobSerializer, FixedSerializer>();
        services.AddScheduling().WithInMemoryStore().AddPendingRunJob();
        _provider = services.BuildServiceProvider();
        _executor = _provider.GetServices<IJobTypeExecutor>()
            .Single(e => string.Equals(e.TypeName, typeof(PendingRun).FullName, StringComparison.Ordinal));
        _ctx = new JobContext { JobId = JobId.New(), Attempt = 1, ScheduledAt = DateTimeOffset.UtcNow, Services = _provider };
    }

    public void Dispose()
    {
        PendingRun.ThrowOnRun = null;
        _provider.Dispose();
    }

    [Fact]
    public async Task Execute_WhoseJobIsPending_AllocatesNothing()
    {
        // Exact: the job's task is returned as is. The async method it replaced allocated a 136 B
        // state machine box per run when the job was pending.
        var runs = new ValueTask[CountGateCalls()];
        var next = 0;

        AllocationGate.AssertBudget(
            0, Calls, () => runs[next++ % runs.Length] = _executor.ExecuteAsync(_payload, _ctx, CancellationToken.None),
            "generated executor with a pending job");

        next.Should().Be(runs.Length);
        runs.Should().OnlyContain(r => !r.IsCompleted);
        PendingRun.Pending.SetResult();
        foreach (var run in runs)
            await run.ConfigureAwait(true);
    }

    [Fact]
    public async Task Execute_WhenTheJobThrowsBeforeReturningATask_FaultsTheReturnedTask()
    {
        var boom = new InvalidOperationException("boom");
        PendingRun.ThrowOnRun = boom;

        ValueTask run = default;
        var call = () => run = _executor.ExecuteAsync(_payload, _ctx, CancellationToken.None);

        call.Should().NotThrow("the failure belongs to the returned task, as with an async method");
        var thrown = await run.AsTask().Awaiting(t => t).Should().ThrowAsync<InvalidOperationException>();
        thrown.Which.Should().BeSameAs(boom);
    }

    [Fact]
    public async Task Execute_WhenTheJobCancelsBeforeReturningATask_CancelsTheReturnedTask()
    {
        var canceled = new OperationCanceledException("stop");
        PendingRun.ThrowOnRun = canceled;

        ValueTask run = default;
        var call = () => run = _executor.ExecuteAsync(_payload, _ctx, CancellationToken.None);

        call.Should().NotThrow();
        run.IsCanceled.Should().BeTrue("a synchronous cancellation cancels the task, as it did with the async method");
        var thrown = await run.AsTask().Awaiting(t => t).Should().ThrowAsync<OperationCanceledException>();
        thrown.Which.Should().BeSameAs(canceled);
    }

    [Fact]
    public async Task Execute_WhenTheSerializerThrows_FaultsTheReturnedTask()
    {
        var boom = new FormatException("bad payload");
        FixedSerializer.ThrowOnDeserialize = boom;
        try
        {
            ValueTask run = default;
            var call = () => run = _executor.ExecuteAsync(_payload, _ctx, CancellationToken.None);

            call.Should().NotThrow();
            var thrown = await run.AsTask().Awaiting(t => t).Should().ThrowAsync<FormatException>();
            thrown.Which.Should().BeSameAs(boom);
        }
        finally
        {
            FixedSerializer.ThrowOnDeserialize = null;
        }
    }

    [Fact]
    public async Task MediatorExecutor_WhoseHandlerIsPending_AllocatesNothing()
    {
        // Exact: the handler's task is returned as is, converted without a copy.
        var handler = new PendingHandler();
        var executor = new MediatorJobTypeExecutor<PendingRequest>(new MediatorSerializer(), handler);
        var runs = new ValueTask[CountGateCalls()];
        var next = 0;

        AllocationGate.AssertBudget(
            0, Calls, () => runs[next++ % runs.Length] = executor.ExecuteAsync(_payload, _ctx, CancellationToken.None),
            "MediatorJobTypeExecutor with a pending handler");

        next.Should().Be(runs.Length);
        runs.Should().OnlyContain(r => !r.IsCompleted);
        handler.Pending.SetResult(Unit.Value);
        foreach (var run in runs)
            await run.ConfigureAwait(true);
    }

    [Fact]
    public async Task MediatorExecutor_WhenTheHandlerThrowsBeforeReturningATask_FaultsTheReturnedTask()
    {
        var boom = new InvalidOperationException("boom");
        var executor = new MediatorJobTypeExecutor<PendingRequest>(new MediatorSerializer(), new PendingHandler { ThrowOnHandle = boom });

        ValueTask run = default;
        var call = () => run = executor.ExecuteAsync(_payload, _ctx, CancellationToken.None);

        call.Should().NotThrow();
        var thrown = await run.AsTask().Awaiting(t => t).Should().ThrowAsync<InvalidOperationException>();
        thrown.Which.Should().BeSameAs(boom);
    }

    [Fact]
    public async Task MediatorExecutor_WhenTheHandlerCancelsBeforeReturningATask_CancelsTheReturnedTask()
    {
        var canceled = new OperationCanceledException("stop");
        var executor = new MediatorJobTypeExecutor<PendingRequest>(new MediatorSerializer(), new PendingHandler { ThrowOnHandle = canceled });

        ValueTask run = default;
        var call = () => run = executor.ExecuteAsync(_payload, _ctx, CancellationToken.None);

        call.Should().NotThrow();
        run.IsCanceled.Should().BeTrue();
        var thrown = await run.AsTask().Awaiting(t => t).Should().ThrowAsync<OperationCanceledException>();
        thrown.Which.Should().BeSameAs(canceled);
    }

    [Fact]
    public async Task MediatorExecutor_WhoseHandlerFailsLater_FaultsTheReturnedTaskWithTheSameException()
    {
        var boom = new InvalidOperationException("later");
        var handler = new PendingHandler();
        var executor = new MediatorJobTypeExecutor<PendingRequest>(new MediatorSerializer(), handler);

        var run = executor.ExecuteAsync(_payload, _ctx, CancellationToken.None);
        run.IsCompleted.Should().BeFalse();
        handler.Pending.SetException(boom);

        var thrown = await run.AsTask().Awaiting(t => t).Should().ThrowAsync<InvalidOperationException>();
        thrown.Which.Should().BeSameAs(boom);
    }

    [Fact]
    public async Task MediatorExecutor_WhoseHandlerCompletesSynchronouslyOnAPooledSource_ConsumesTheResult()
    {
        var source = new CountingSource();
        var executor = new MediatorJobTypeExecutor<PendingRequest>(new MediatorSerializer(), new SourceHandler(source));

        await executor.ExecuteAsync(_payload, _ctx, CancellationToken.None);

        source.GetResultCalls.Should().Be(1, "a completed IValueTaskSource result is consumed before it is dropped");
    }

    // How many times AllocationGate.AssertBudget calls its action for Calls iterations: counted
    // rather than assumed, because every call stores one pending task.
    private static int CountGateCalls()
    {
        var calls = 0;
        AllocationGate.AssertBudget(0, Calls, () => calls++, "counting the gate's calls");
        return calls;
    }

    private sealed class FixedSerializer : IJobSerializer
    {
        private static readonly PendingRun s_job = new() { Id = 1 };

        public static Exception? ThrowOnDeserialize { get; set; }

        public byte[] Serialize<T>(T job) where T : notnull => [1];

        public T Deserialize<T>(byte[] payload) where T : notnull
        {
            if (ThrowOnDeserialize is { } ex)
                throw ex;
            return (T)(object)s_job;
        }
    }

    private sealed record PendingRequest : IJob, IRequest<Unit>
    {
        public ValueTask ExecuteAsync(JobContext ctx, CancellationToken ct) => ValueTask.CompletedTask;
    }

    private sealed class PendingHandler : IRequestHandler<PendingRequest, Unit>
    {
        public TaskCompletionSource<Unit> Pending { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Exception? ThrowOnHandle { get; init; }

        public ValueTask<Unit> Handle(PendingRequest request, CancellationToken ct)
        {
            if (ThrowOnHandle is { } ex)
                throw ex;
            return new ValueTask<Unit>(Pending.Task);
        }
    }

    private sealed class CountingSource : IValueTaskSource<Unit>
    {
        private ManualResetValueTaskSourceCore<Unit> _core;

        public int GetResultCalls { get; private set; }

        public ValueTask<Unit> Completed()
        {
            _core.SetResult(Unit.Value);
            return new ValueTask<Unit>(this, _core.Version);
        }

        public Unit GetResult(short token)
        {
            GetResultCalls++;
            return _core.GetResult(token);
        }

        public ValueTaskSourceStatus GetStatus(short token) => _core.GetStatus(token);

        public void OnCompleted(Action<object?> continuation, object? state, short token, ValueTaskSourceOnCompletedFlags flags)
            => _core.OnCompleted(continuation, state, token, flags);
    }

    private sealed class SourceHandler(CountingSource source) : IRequestHandler<PendingRequest, Unit>
    {
        public ValueTask<Unit> Handle(PendingRequest request, CancellationToken ct) => source.Completed();
    }

    private sealed class MediatorSerializer : IJobSerializer
    {
        private static readonly PendingRequest s_request = new();

        public byte[] Serialize<T>(T job) where T : notnull => [1];

        public T Deserialize<T>(byte[] payload) where T : notnull => (T)(object)s_request;
    }
}
