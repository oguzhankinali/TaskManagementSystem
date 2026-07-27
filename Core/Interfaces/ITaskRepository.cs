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
        TaskItem GetById(int id);
        List<TaskItem> GetAll();
        void Add(TaskItem task);
        void Update(TaskItem task);
        void Delete(int id);
    }
}
