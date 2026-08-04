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
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await _taskService.GetAllAsync();
            return Ok(tasks);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTaskById([FromRoute(Name = "id")] int id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task == null)
            {
                return NotFound("Görev bulunamadı."); 
            }
            return Ok(task); 
        }
        [HttpPost]
        public async Task<IActionResult> CreateTask(TaskCreateDto taskCreateDto)
        {
            await _taskService.AddAsync(taskCreateDto);
            return Ok("Görev başarıyla eklendi.");
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTask([FromRoute(Name = "id")] int id, TaskUpdateDto taskUpdateDto)
        {
            await _taskService.UpdateAsync(id, taskUpdateDto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            await _taskService.DeleteAsync(id);
            return Ok();
        }
    }

        
}




