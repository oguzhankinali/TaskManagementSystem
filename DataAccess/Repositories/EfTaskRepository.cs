using Core.Entities;
using Core.Interfaces;
using DataAccess.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class EfTaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;
        public EfTaskRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(TaskItem task)
        {
            _context.Tasks.Add(task);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var task = _context.Tasks.Find(id);
            if(task != null)
            {
                _context.Tasks.Remove(task);
                _context.SaveChanges();
            }

        }

        public List<TaskItem> GetAll()
        {
            var tasks = _context.Tasks.ToList();
            return tasks;
        }

        public TaskItem GetById(int id)
        {
            var task = _context.Tasks.Find(id);
            return task;
        }

        public void Update(TaskItem task)
        {
            _context.Tasks.Update(task);
            _context.SaveChanges();

        }
    }
}
