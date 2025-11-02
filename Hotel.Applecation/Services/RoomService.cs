using Hotel.Applecation.Contracts;
using Hotel.Applecation.IServices;
using Hotel.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Applecation.Services
{
    public class RoomService : IRoomService
    {
        private readonly IUnitWork unitWork;

        public RoomService(IUnitWork unitWork)
        {
            this.unitWork = unitWork;
        }

        public async Task<Room> CreateAsync(Room rom)
        {
            return await unitWork.RoomRepository.CreateAsync(rom);
        }

        public void DeleteAsync(Room rom)
        {
            unitWork.RoomRepository.DeleteAsync(rom);
        }

        public async Task<IEnumerable<Room>> GetAllAsync()
        {
            return await (await unitWork.RoomRepository.GetAllAsync()).ToListAsync();
        }

        public async Task<Room> GetById(int Id)
        {
            return await unitWork.RoomRepository.GetById(Id);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await unitWork.RoomRepository.SaveChangesAsync();
        }

        public async Task<Room> Update(Room rom)
        {
            var updatedRom = await unitWork.RoomRepository.Update(rom);
            return updatedRom;
        }
    }
}
