using Hotel.Applecation.Contracts;
using Hotel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Applecation.IServices
{
    public interface IUnitWork
    {
        IGenericRepository<Room> RoomRepository { get; }
        IGenericRepository<Category> CategoryRepository { get; }
        Task<int> SaveChangesAsync();
    }
}
