using Core.Interfaces;
using DataAccess.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly AppDbContext _context;
        private ITaskRepository? _taskRepository;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }
        public ITaskRepository Tasks => _taskRepository ??= new EfTaskRepository(_context);
        public  Task<int> SaveChangesAsync()
        {
            return  _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
