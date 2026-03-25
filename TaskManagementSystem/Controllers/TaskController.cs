using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.Interfaces;
using TaskManagementAPI.Models;
using TaskManagementAPI.Services;


[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _service;

    public TasksController(ITaskService service)
    {
        _service = service;
    }

    // 🔹 GET ALL TASKS (Admin + User)
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetTasks());
    }

    // 🔹 CREATE TASK (Admin + User)
    [Authorize(Roles = "Admin,User")]
    [HttpPost]
    public IActionResult Create(TaskItem task)
    {
        _service.CreateTask(task);
        return Ok(task);
    }

    // 🔹 UPDATE TASK (Admin only or both if you want)
    [Authorize(Roles = "Admin,User")]
    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem task)
    {
        task.Id = id;
        _service.UpdateTask(task);
        return Ok(task);
    }

    // 🔹 DELETE TASK (Admin only)
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _service.DeleteTask(id);
        return Ok("Deleted by Admin");
    }

    // 🔹 CHECK TOKEN (for debugging) -//this is  uncomment only for swagger check
    [HttpGet("check")]
    public IActionResult Check()
    {
        var header = Request.Headers["Authorization"].ToString();
        return Ok(header);
    }
}