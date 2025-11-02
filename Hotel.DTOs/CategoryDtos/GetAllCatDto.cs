using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.DTOs.CategoryDtos
{
    public class GetAllCatDto
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string? Description { get; set; }
    }
}
