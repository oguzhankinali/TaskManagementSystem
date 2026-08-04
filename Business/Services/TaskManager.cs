using AutoMapper;
using Core.DTOs;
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
        private readonly IMapper _mapper;
        public TaskManager (ITaskRepository taskRepository, IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        public void Add(TaskCreateDto taskCreateDto)
        {
            var task = _mapper.Map<TaskItem>(taskCreateDto);
            if (task == null)
            {
                throw new Exception("Eklenecek görev verisi boş olamaz!");
            }

            if (string.IsNullOrWhiteSpace(task.Title))
            {
                throw new Exception("Görev başlığı boş bırakılamaz!");
            }

            if (task.Title.Length < 3)
            {
                throw new Exception("Görev başlığı en az 3 karakter olmalıdır!");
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

        public List<TaskResponseDto> GetAll()
        {
            var tasks = _taskRepository.GetAll();
            return _mapper.Map<List<TaskResponseDto>>(tasks);
        }

        public TaskResponseDto GetById(int id)
        {
            if(id<=0)
                throw new Exception("Geçersiz Görev ID bilgisi!");
            var task = _taskRepository.GetById(id);
            if (task == null)
                throw new Exception("Geçersiz Görev ID bilgisi!");
            return _mapper.Map<TaskResponseDto>(task);
        }

        public void Update(int id, TaskUpdateDto taskUpdateDto)
        {
            var existingTask = _taskRepository.GetById(id);

            if (taskUpdateDto == null || id <= 0)
            {
                throw new Exception("Güncellenecek geçerli bir görev bulunamadı.");
            }
            if (existingTask == null)
            {
                throw new Exception("Güncellenmek istenen görev veritabanında kayıtlı değil!");
            }

            if (string.IsNullOrWhiteSpace(taskUpdateDto.Title))
            {
                throw new Exception("Görev başlığı boş bırakılamaz!");
            }
            _mapper.Map(taskUpdateDto, existingTask);


            _taskRepository.Update(existingTask);
        }
    }
}