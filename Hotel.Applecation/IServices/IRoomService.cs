using Hotel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Applecation.IServices
{
    public interface IRoomService
    {
        public Task<IEnumerable<Room>> GetAllAsync();
        public Task<Room> CreateAsync(Room rom);
        public Task<Room> GetById(int Id);
        public Task<Room> Update(Room rom);
        public void DeleteAsync(Room rom);
        public Task<int> SaveChangesAsync();
    }
}
