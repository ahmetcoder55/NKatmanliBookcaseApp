using System;
using System.Collections.Generic;
using System.Text;

namespace KitaplikApp.DataAccess.Abstract
{
    public interface IUnitOfWork
    {
        public IBookRepository Books { get; }

        Task SaveChangesAsync();
    }
}
