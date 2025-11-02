using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.DTOs.RoomDtos
{
    public class GetAllRoomsDto
    {
        public int Id { get; set; }
        [Required]
        public int RoomNumber { get; set; }
        [Required]
        public int Floor { get; set; }
        [Required]
        public decimal PricePerNight { get; set; }

        public bool IsAvailable { get; set; } = true;
        public string CategoryName { get; set; }
    }
}
