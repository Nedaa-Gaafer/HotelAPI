using Hotel.DTOs.CategoryDtos;
using Hotel.DTOs.RoomDtos;
using Hotel.DTOs.UserDtos;
using Hotel.Models;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Applecation.Mappers
{
    internal class MapsterConfiguration
    {
        public static void Configure()
        {
            TypeAdapterConfig<Category, CreateCatDto>.NewConfig().TwoWays();
            TypeAdapterConfig<Category, GetAllCatDto>.NewConfig().TwoWays();
            TypeAdapterConfig<AppUser, RegisterDto>.NewConfig().TwoWays();
            TypeAdapterConfig<AppUser, LoginDto>.NewConfig().TwoWays();
            //TypeAdapterConfig<AppUser, UserRegister>.NewConfig().
            //    Map(dest => dest.Password, src => src.PasswordHash).TwoWays();
            TypeAdapterConfig<Room, CreateRoomDto>.NewConfig().TwoWays();
            TypeAdapterConfig<Room, GetAllRoomsDto>.NewConfig().TwoWays();





        }
    }
}
