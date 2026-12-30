namespace ZeroAlloc.Scheduling.Tests;

/// <summary>
/// A job with state, so the generator emits the executor that deserializes the payload. Its run
/// stays pending until the test completes <see cref="Pending"/>, as every real job that awaits I/O
/// does, and it can throw before it returns a task.
/// </summary>
[Job]
public sealed class PendingRun : IJob
{
    public static TaskCompletionSource Pending { get; set; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Thrown from <see cref="ExecuteAsync"/> before it returns a task, when set.</summary>
    public static Exception? ThrowOnRun { get; set; }

    public int Id { get; set; }

    public ValueTask ExecuteAsync(JobContext ctx, CancellationToken ct)
    {
        if (ThrowOnRun is { } ex)
            throw ex;
        return new ValueTask(Pending.Task);
    }
}
