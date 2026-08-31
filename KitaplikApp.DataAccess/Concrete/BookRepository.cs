using KitaplikApp.DataAccess.Abstract;
using KitaplikApp.DataAccess.Concrete.Context;
using KitaplikApp.Entities.Concrete;

namespace KitaplikApp.DataAccess.Concrete
{
    public class BookRepository : GenericRepository<Book, AppDbContext>, IBookRepository
    {
        public BookRepository(AppDbContext context) : base(context)
        {
        }
    }
}