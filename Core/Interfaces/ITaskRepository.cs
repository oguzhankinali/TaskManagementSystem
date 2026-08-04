using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface ITaskRepository
    {
        Task<TaskItem?> GetByIdAsync(int id);
        Task<List<TaskItem>> GetAllAsync();
        Task AddAsync(TaskItem task);
        void Update(TaskItem task);
        void Delete(TaskItem task);

        Task SaveChangesAsync();
    }
}
