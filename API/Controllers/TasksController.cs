using Core.Interfaces;
using Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Core.DTOs;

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
        public IActionResult CreateTask(TaskCreateDto taskCreateDto)
        {
            _taskService.Add(taskCreateDto);
            return Ok("Görev başarıyla eklendi.");
        }
        [HttpPut("{id:int}")]
        public IActionResult UpdateTask([FromRoute(Name = "id")] int id, TaskUpdateDto taskUpdateDto)
        {
            _taskService.Update(id, taskUpdateDto);
            return Ok(taskUpdateDto);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteTask(int id)
        {
            _taskService.Delete(id);
            return Ok();
        }
    }

        
}




