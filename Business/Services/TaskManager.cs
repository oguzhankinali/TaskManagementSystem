using AutoMapper;
using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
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

        public async Task AddAsync(TaskCreateDto taskCreateDto)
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

            await _taskRepository.AddAsync(task);
            await _taskRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new Exception("Geçersiz Görev ID bilgisi!");
            }
            var existingTask = await _taskRepository.GetByIdAsync(id);
            if (existingTask == null)
            {
                throw new NotFoundException("Silinmek istenen görev veritabanında bulunamadı.");
            }
             _taskRepository.Delete(existingTask);
            await _taskRepository.SaveChangesAsync();
        }

        public async Task<List<TaskResponseDto>> GetAllAsync()
        {
            var tasks = await _taskRepository.GetAllAsync();
            return _mapper.Map<List<TaskResponseDto>>(tasks);
        }

        public async Task<TaskResponseDto?> GetByIdAsync(int id)
        {
            if(id<=0)
                throw new Exception("Geçersiz Görev ID bilgisi!");
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
                throw new NotFoundException("Görev bulunamadı.");
            return _mapper.Map<TaskResponseDto>(task);
        }

        public async Task UpdateAsync(int id, TaskUpdateDto taskUpdateDto)
        {

            if (taskUpdateDto == null || id <= 0)
            {
                throw new Exception("Güncellenecek geçerli bir görev bulunamadı.");
            }
            var existingTask = await _taskRepository.GetByIdAsync(id);

            if (existingTask == null)
            {
                throw new NotFoundException("Görev bulunamadı.");
            }

            if (string.IsNullOrWhiteSpace(taskUpdateDto.Title))
            {
                throw new Exception("Görev başlığı boş bırakılamaz!");
            }


             _mapper.Map(taskUpdateDto, existingTask);

             _taskRepository.Update(existingTask);
            await _taskRepository.SaveChangesAsync();
        }
    }
}