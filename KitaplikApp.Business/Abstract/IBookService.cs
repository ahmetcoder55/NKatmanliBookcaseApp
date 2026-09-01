using KitaplikApp.Entities.Concrete;
using KitaplikApp.Entities.Concrete.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitaplikApp.Business.Abstract
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllBooksAsync();

        Task AddBookAsync(CreateBookDto bookDto);
    }
}
