using KitaplikApp.Business.Abstract;
using KitaplikApp.DataAccess.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitaplikApp.Business.Concrete
{
    public class ServiceManager : IServiceManager
    {

        private readonly Lazy<IBookService> _productService;

        public ServiceManager(IUnitOfWork uow)
        {
            // Lazy ile servis sadece çağırıldığında (ihtiyaç duyulduğunda) ayağa kalkar, RAM dostudur.
            _productService = new Lazy<IBookService>(() => new BookService(uow));
        }

        public IBookService BookService => _productService.Value;
    }
}
