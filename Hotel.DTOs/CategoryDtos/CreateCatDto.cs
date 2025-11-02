using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.DTOs.CategoryDtos
{
    public class CreateCatDto
    {
        public string Type { get; set; }
        public string? Description { get; set; }
    }
}
