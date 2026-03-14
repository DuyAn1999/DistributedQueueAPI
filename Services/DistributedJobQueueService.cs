using DistributedQueueAPI.Models;

namespace DistributedQueueAPI.Services;

public class DistributedJobQueueService : IDistributedJobQueueService
{
    private static readonly Queue<DistributedJob> _jobQueue = new();
    private static readonly Dictionary<string, DistributedJob> _jobStore = new();
    private readonly object _lockObject = new();

    public Task<string> EnqueueJobAsync(DistributedJob job)
    {
        lock (_lockObject)
        {
            _jobQueue.Enqueue(job);
            _jobStore[job.Id] = job;
        }
        return Task.FromResult(job.Id);
    }

    public Task<DistributedJob?> DequeueJobAsync()
    {
        lock (_lockObject)
        {
            if (_jobQueue.TryDequeue(out var job))
            {
                job.Status = JobStatus.Processing;
                job.StartedAt = DateTime.UtcNow;
                return Task.FromResult<DistributedJob?>(job);
            }
        }
        return Task.FromResult<DistributedJob?>(null);
    }

    public Task<DistributedJob?> GetJobStatusAsync(string jobId)
    {
        lock (_lockObject)
        {
            _jobStore.TryGetValue(jobId, out var job);
            return Task.FromResult(job);
        }
    }

    public Task UpdateJobStatusAsync(string jobId, JobStatus status, string? errorMessage = null)
    {
        lock (_lockObject)
        {
            if (_jobStore.TryGetValue(jobId, out var job))
            {
                job.Status = status;
                job.ErrorMessage = errorMessage;

                if (status == JobStatus.Completed || status == JobStatus.Failed)
                {
                    job.CompletedAt = DateTime.UtcNow;
                }
            }
        }
        return Task.CompletedTask;
    }
}
