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
        TaskResponseDto GetById(int id);
        List<TaskResponseDto> GetAll();
        void Add(TaskCreateDto taskCreateDto);
        void Update(int id, TaskUpdateDto taskUpdateDto);
        void Delete(int id);
    }
}
