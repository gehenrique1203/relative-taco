using Microsoft.AspNetCore.Mvc;

namespace FocusPulse.TaskService.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ILogger<TasksController> _logger;

    public TasksController(ILogger<TasksController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Get()
    {
        _logger.LogInformation("Fetching placeholder tasks.");
        var tasks = new[]
        {
            new { Id = Guid.NewGuid(), Title = "Setup the project structure", IsCompleted = true },
            new { Id = Guid.NewGuid(), Title = "Create the Task entity", IsCompleted = true },
            new { Id = Guid.NewGuid(), Title = "Add a placeholder controller", IsCompleted = false }
        };

        return Ok(tasks);
    }
}
