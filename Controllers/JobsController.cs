using DistributedQueueAPI.Models;
using DistributedQueueAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace DistributedQueueAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController(IDistributedJobQueueService queueService) : ControllerBase
{
    private readonly IDistributedJobQueueService _queueService = queueService;

    [HttpPost("enqueue")]
    public async Task<ActionResult<string>> EnqueueJob([FromBody] CreateJobRequest request)
    {
        var job = new DistributedJob
        {
            JobName = request.JobName,
            Payload = request.Payload
        };

        var jobId = await _queueService.EnqueueJobAsync(job);
        return Ok(jobId);
    }

    [HttpGet("dequeue")]
    public async Task<ActionResult<DistributedJob>> DequeueJob()
    {
        var job = await _queueService.DequeueJobAsync();
        if (job == null)
            return NotFound("No jobs in queue");

        return Ok(job);
    }

    [HttpGet("{jobId}/status")]
    public async Task<ActionResult<DistributedJob>> GetJobStatus(string jobId)
    {
        var job = await _queueService.GetJobStatusAsync(jobId);
        if (job == null)
            return NotFound($"Job {jobId} not found");

        return Ok(job);
    }

    [HttpPut("{jobId}/status")]
    public async Task<IActionResult> UpdateJobStatus(string jobId, [FromBody] UpdateJobStatusRequest request)
    {
        await _queueService.UpdateJobStatusAsync(jobId, request.Status, request.ErrorMessage);
        return NoContent();
    }
}

public class CreateJobRequest
{
    public string JobName { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
}

public class UpdateJobStatusRequest
{
    public JobStatus Status { get; set; }
    public string? ErrorMessage { get; set; }
}
