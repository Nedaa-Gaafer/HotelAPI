using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Models
{
    public class Category: BaseEntity
    {
        public string Type { get; set; }
        public string? Description { get; set; }
        public List<Room> Rooms { get; set; } = new();
    }
}
