using Hotel.Applecation.Contracts;
using Hotel.Applecation.IServices;
using Hotel.DAL.Infrastructure;
using Hotel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.DAL.UnitOfWork
{
    public  class UnitWork: IUnitWork
    {
        private readonly HotelDbContext _context;

        private  IGenericRepository<Room> _roomsRepository;
        private  IGenericRepository<Category> _catRepository;

        public UnitWork(HotelDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<Room> RoomRepository
        {
            get
            {
                if(_roomsRepository == null)
                {
                    _roomsRepository = new GenericRepository<Room>(_context);
                }
                return _roomsRepository;
            }
        }

        public IGenericRepository<Category> CategoryRepository
        {
            get
            {
                if (_catRepository == null)
                {
                    _catRepository = new GenericRepository<Category>(_context);
                }
                return _catRepository;
            }
        }


        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }


    }
}
