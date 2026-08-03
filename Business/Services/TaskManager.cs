using Business.Interfaces;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class TaskManager : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        public TaskManager (ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;

        }

        public void Add(TaskItem task)
        {
            if (task == null)
            {
                throw new Exception("Eklenecek görev verisi boş olamaz!");
            }

            if (string.IsNullOrWhiteSpace(task.Title))
            {
                throw new Exception("İş Kuralı İhlali: Görev başlığı boş bırakılamaz!");
            }

            if (task.Title.Length < 3)
            {
                throw new Exception("İş Kuralı İhlali: Görev başlığı en az 3 karakter olmalıdır!");
            }

            _taskRepository.Add(task);
        }

        public void Delete(int id)
        {
            if (id <= 0)
            {
                throw new Exception("Geçersiz Görev ID bilgisi!");
            }
            var existingTask = _taskRepository.GetById(id);
            if (existingTask == null)
            {
                throw new Exception("Silinmek istenen görev sistemde bulunamadı!");
            }
            _taskRepository.Delete(id);
        }

        public List<TaskItem> GetAll()
        {
           var tasks = _taskRepository.GetAll();
            return tasks ?? new List<TaskItem>();
        }

        public TaskItem GetById(int id)
        {
            if(id<=0)
                throw new Exception("Geçersiz Görev ID bilgisi!");
            var task = _taskRepository.GetById(id);
            if (task == null)
                throw new Exception("Geçersiz Görev ID bilgisi!");
            return task;
        }

        public void Update(TaskItem task)
        {
            if (task == null || task.Id <= 0)
            {
                throw new Exception("Güncellenecek geçerli bir görev bulunamadı.");
            }

            var existingTask = _taskRepository.GetById(task.Id);
            if (existingTask == null)
            {
                throw new Exception("Güncellenmek istenen görev veritabanında kayıtlı değil!");
            }

            if (string.IsNullOrWhiteSpace(task.Title))
            {
                throw new Exception("Görev başlığı boş bırakılamaz!");
            }

            _taskRepository.Update(task);
        }
    }
}





namespace m 
{
    public class X
    {
        
    }
}
namespace m 
{
    public class Y
    {

    }
}
namespace a
{
       namespace m { 
        public class Z
        {

        }
        }

}
m.