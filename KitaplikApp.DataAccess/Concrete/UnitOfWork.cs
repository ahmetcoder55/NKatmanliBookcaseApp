using KitaplikApp.DataAccess.Abstract;
using KitaplikApp.DataAccess.Concrete.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitaplikApp.DataAccess.Concrete
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        private readonly Lazy<IBookRepository> _repository;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            _repository = new Lazy<IBookRepository>();
        }

        public IBookRepository Books => _repository.Value;

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
