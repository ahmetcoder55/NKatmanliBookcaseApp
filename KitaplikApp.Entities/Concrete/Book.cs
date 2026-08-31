using KitaplikApp.Entities.Abstract;

namespace KitaplikApp.Entities.Concrete
{
    public class Book:BaseEntity,IEntity
    {
        public String? BookName { get; set; }=string.Empty;

        public String? WriterName { get; set; }

    }
}