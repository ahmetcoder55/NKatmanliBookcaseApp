using System;
using System.Collections.Generic;
using System.Text;

namespace KitaplikApp.Business.Abstract
{
    public interface IServiceManager
    {
        public IBookService BookService { get; }
    }
}
