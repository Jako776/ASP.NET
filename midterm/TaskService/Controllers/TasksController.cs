using Microsoft.AspNetCore.Mvc;
using TaskService.Models;
using TaskService.Repositories;

namespace TaskService.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController(ITaskRepository repository) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() => Ok(repository.GetAll());

    [HttpPost("bug")]
    public IActionResult CreateBug([FromBody] CreateBugRequest request)
    {
        var task = new BugReportTask
        {
            Title = request.Title,
            SeverityLevel = request.SeverityLevel
        };

        task.OnTaskCompleted += t => Console.WriteLine($"[Event] Task completed: {t.Title} (Id: {t.Id})");

        repository.Add(task);
        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
    }

    [HttpPut("{id:guid}/complete")]
    public IActionResult Complete(Guid id)
    {
        var task = repository.GetById(id);
        if (task is null) return NotFound();

        task.CompleteTask();
        return NoContent();
    }
}

public record CreateBugRequest(string Title, SeverityLevel SeverityLevel);
