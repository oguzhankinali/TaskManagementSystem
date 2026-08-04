using Core.DTOs;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskResponseDto>> GetAllAsync();
        Task<TaskResponseDto?> GetByIdAsync(int id);
        Task AddAsync(TaskCreateDto taskCreateDto);
        Task UpdateAsync(int id, TaskUpdateDto taskUpdateDto);
        Task DeleteAsync(int id);
    }
}
