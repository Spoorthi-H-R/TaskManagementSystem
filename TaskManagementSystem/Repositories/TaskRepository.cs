using TaskManagementAPI.Data;
using TaskManagementAPI.Interfaces;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories
{
        public class TaskRepository : ITaskRepository
        {
            private readonly AppDbContext _context;

            public TaskRepository(AppDbContext context)
            {
                _context = context;
            }

            public List<TaskItem> GetAll()
            {
                return _context.Tasks.ToList();
            }

            public TaskItem GetById(int id)
            {
                return _context.Tasks.Find(id);
            }

        public void Add(TaskItem task)
        {
            try
            {
                _context.Tasks.Add(task);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException?.Message);
                throw;
            }
        }

        public void Update(TaskItem task)
        {
            var existingTask = _context.Tasks.Find(task.Id);

            if (existingTask == null)
            {
                throw new Exception("Task not found");
            }

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.IsCompleted = task.IsCompleted;

            _context.SaveChanges();
        }

        public void Delete(int id)
            {
                var task = _context.Tasks.Find(id);
                if (task != null)
                {
                    _context.Tasks.Remove(task);
                    _context.SaveChanges();
                }
            }


        }
    }
