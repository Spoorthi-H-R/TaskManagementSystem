using TaskManagementAPI.Interfaces;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Services
{
        public class TaskService : ITaskService
        {
            private readonly ITaskRepository _repo;

            public TaskService(ITaskRepository repo)
            {
                _repo = repo;
            }

            public List<TaskItem> GetTasks() => _repo.GetAll();

            public TaskItem GetTask(int id) => _repo.GetById(id);

            public void CreateTask(TaskItem task) => _repo.Add(task);

            public void UpdateTask(TaskItem task) => _repo.Update(task);

            public void DeleteTask(int id) => _repo.Delete(id);
        }
    }

