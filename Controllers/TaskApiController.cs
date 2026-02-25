using Microsoft.AspNetCore.Mvc;
using Task_Manager.Services;
using Task_Manager.Models;
using Microsoft.AspNetCore.Authorization;
namespace Task_Manager.Controllers
{
    [Route("api/tasks")]
    [ApiController]
    [Authorize]
    public class TaskApiController : ControllerBase
    {
        private readonly TaskServices _taskServices;
        public TaskApiController(TaskServices taskservices)
        {
            _taskServices = taskservices;
        }

        [HttpGet]
        [Authorize(Policy = "Permission:Tasks.View")]
        public IActionResult GetAll()
        {
            return Ok(_taskServices.GetAll());
        }
        
        [HttpGet("{Id}")]
        public IActionResult GetById(int id)
        {
            var task = _taskServices.GetById(id);
            if (task == null)
            {
                return null;
            }
            return Ok(task);
        }

        [Authorize(Roles ="Admin")]
        [Authorize(Policy = "Permission:Tasks.Create")]
        [HttpPost]
        public IActionResult Create(TaskItem Tasks)
        {
            _taskServices.Add(Tasks);
            return CreatedAtAction(nameof(GetById), new { Id = Tasks.Id }, Tasks);
        }

        [Authorize(Roles = "Admin")]
        [Authorize(Policy = "Permission:Tasks.Delete")]
        [HttpGet("{Id}")]
        public IActionResult Delete(int Id)
        {
            var task= _taskServices.GetById(Id);
            if (task == null)
                return NotFound();
            _taskServices.Remove(Id);
            return NoContent();
        }
    }
}
