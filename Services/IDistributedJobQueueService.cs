using DistributedQueueAPI.Models;

namespace DistributedQueueAPI.Services;

public interface IDistributedJobQueueService
{
    Task<string> EnqueueJobAsync(DistributedJob job);
    Task<DistributedJob?> DequeueJobAsync();
    Task<DistributedJob?> GetJobStatusAsync(string jobId);
    Task UpdateJobStatusAsync(string jobId, JobStatus status, string? errorMessage = null);
}
