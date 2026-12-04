using Microsoft.AspNetCore.Mvc;
using Tasks.Models;

namespace Tasks.Controllers;

[ApiController]
[Route("api/tasks")]
public class TaskController : ControllerBase {
    public static List<TaskItem> Tasks { get; private set; } = [];

    [HttpGet]
    public ActionResult<List<TaskItem>> GetAll() {
        return Tasks;
    }

    [HttpGet("{id}")]
    public ActionResult<TaskItem> GetById(int id) {
        TaskItem? task = Tasks.FirstOrDefault(t => t.Id == id);

        if (task == null) {
            return NotFound(new ProblemDetails { Title = "Task not found", Detail = $"No task with id {id} was found."});
        }

        return task;
    }

    [HttpPost]
    public ActionResult<TaskItem> CreateTask(TaskItem task) {
        task.Id = Tasks.Count == 0 ? 1 : Tasks.Max(t => t.Id) + 1;

        Tasks.Add(task);

        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }
}
