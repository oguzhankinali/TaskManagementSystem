using Core.Interfaces;
using Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public IActionResult GetAllTasks()
        {
            var tasks = _taskService.GetAll();
            return Ok(tasks);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetTaskById([FromRoute(Name = "id")] int id)
        {
            var task = _taskService.GetById(id);
            return Ok(task);
        }
        [HttpPost]
        public IActionResult CreateTask(TaskItem task)
        {
            task.CreatedAt = DateTime.UtcNow; 
            _taskService.Add(task);
            return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);
        }
        [HttpPut("{id:int}")]
        public IActionResult UpdateTask(TaskItem task)
        {
            _taskService.Update(task);
            return Ok(task);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteTask(int id)
        {
            _taskService.Delete(id);
            return Ok();
        }
    }

        
}




