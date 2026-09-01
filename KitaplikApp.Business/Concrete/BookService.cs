using KitaplikApp.Business.Abstract;
using KitaplikApp.DataAccess.Abstract;
using KitaplikApp.Entities.Concrete;
using KitaplikApp.Entities.Concrete.DTOs;
using KitaplikApp.Entities.Concrete.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitaplikApp.Business.Concrete
{
    public class BookService : IBookService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task AddBookAsync(CreateBookDto bookDto)
        {
           if(bookDto==null)
            {
                throw new NewException("Book nesnesi boş olamaz");
            }
            await _unitOfWork.Books.AddAsync(new Book
            {
                BookName= bookDto.BookName,
                CreatedAt= DateTime.UtcNow,
                Description=bookDto.Description,
                Name=bookDto.Name,
                WriterName=bookDto.WriterName,
            });
            await _unitOfWork.SaveChangesAsync();
        }

        public Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return _unitOfWork.Books.GetAllAsync();
        }
    }
}
