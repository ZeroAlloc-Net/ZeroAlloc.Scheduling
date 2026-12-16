using System.Runtime.ExceptionServices;
using ZeroAlloc.Mediator;

namespace ZeroAlloc.Scheduling.Mediator;

/// <summary>
/// Executes a job by deserializing it as an <see cref="IRequest{TResponse}"/> and dispatching via
/// <see cref="IRequestHandler{TRequest,TResponse}"/>.
/// </summary>
public sealed class MediatorJobTypeExecutor<TJob> : IJobTypeExecutor
    where TJob : IJob, IRequest<Unit>
{
    private readonly IJobSerializer _serializer;
    private readonly IRequestHandler<TJob, Unit> _handler;

    public MediatorJobTypeExecutor(IJobSerializer serializer, IRequestHandler<TJob, Unit> handler)
    {
        _serializer = serializer;
        _handler = handler;
    }

    public string TypeName => typeof(TJob).FullName!;
    public int MaxAttempts => 0;

    // Forwards the handler's task, so a handler that has not finished when it returns costs no state
    // machine. A failure before the handler returns a task goes into the returned task, as it did
    // when this method was async, and a cancellation keeps its exception instance.
    public ValueTask ExecuteAsync(byte[] payload, JobContext ctx, CancellationToken ct)
    {
        try
        {
            var job = _serializer.Deserialize<TJob>(payload);
            var handled = _handler.Handle(job, ct);
            if (!handled.IsCompletedSuccessfully)
                return new ValueTask(handled.AsTask());

            // A completed result may be backed by a reusable IValueTaskSource, which only returns
            // to its pool once GetResult has run, as the await did.
            handled.GetAwaiter().GetResult();
            return default;
        }
        catch (OperationCanceledException ex)
        {
            return Canceled(ex);
        }
        catch (Exception ex)
        {
            return ValueTask.FromException(ex);
        }
    }

    private static async ValueTask Canceled(OperationCanceledException ex)
    {
        await Task.CompletedTask.ConfigureAwait(false);
        ExceptionDispatchInfo.Capture(ex).Throw();
    }
}
