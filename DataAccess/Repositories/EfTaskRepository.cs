using Core.Entities;
using Core.Interfaces;
using DataAccess.Contexts;
using Microsoft.EntityFrameworkCore;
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
        public async Task AddAsync(TaskItem task)
        {
            await _context.Tasks.AddAsync(task);
        }

        public void Delete(TaskItem task)
        {            
                _context.Tasks.Remove(task);
        }

        public async Task<List<TaskItem>> GetAllAsync()
        {
            var tasks = await _context.Tasks.ToListAsync();
            return tasks;
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            return task;
        }

        public  void Update(TaskItem task)
        {
             _context.Tasks.Update(task);
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
