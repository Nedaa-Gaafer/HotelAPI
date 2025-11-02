using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Models
{
    public class AppUser: IdentityUser
    {
        public string PersonalIdNumber { get; set; }
        public string Address { get; set; }
        public List<Room> Rooms { get; set; }
    }
}
