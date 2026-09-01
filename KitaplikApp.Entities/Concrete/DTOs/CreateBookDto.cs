using System;
using System.Collections.Generic;
using System.Text;

namespace KitaplikApp.Entities.Concrete.DTOs
{
    public record CreateBookDto
    {
        public String? Name { get; init; }

        public String? Description { get; init; }

        public DateTime? CreatedAt { get; init; } = DateTime.UtcNow;

        public String? BookName { get; init; } = string.Empty;

        public String? WriterName { get; init; }
    }
}
