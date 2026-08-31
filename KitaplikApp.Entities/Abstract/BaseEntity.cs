using System.ComponentModel.DataAnnotations;

namespace KitaplikApp.Entities.Abstract
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public String? Name { get; set; }

        public String? Description { get; set; }

        public DateTime? CreatedAt { get; set; } =DateTime.UtcNow;
    }
}