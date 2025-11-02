using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Models
{
    public class Room: BaseEntity
    {
        [Required]
        public int RoomNumber { get; set; }
        [Required]
        public int Floor { get; set; }
        [Required]
        public decimal PricePerNight { get; set; }

        public bool IsAvailable { get; set; } = true;
        public Category? Category { get; set; }
        public int CategoryId { get; set; }
        public AppUser? User { get; set; }
        public string? UserId { get; set; }
    }
}
