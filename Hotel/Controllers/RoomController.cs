using Hotel.Applecation.IServices;
using Hotel.DTOs.CategoryDtos;
using Hotel.DTOs.RoomDtos;
using Hotel.Models;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService RoomService;

        public RoomController(IRoomService roomService)
        {
            RoomService = roomService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRooms()
        {

            var all = await RoomService.GetAllAsync();
            return Ok(all);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoomById(int id)
        {

            var all = await RoomService.GetById(id);
            return Ok(all);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoom(CreateRoomDto room)
        {
            var addedRoom = room.Adapt<Room>();
            if (room!= null)
            {
                var all = await RoomService.CreateAsync(addedRoom);
                await RoomService.SaveChangesAsync();
                return Created();
            }
            else
            {
                return BadRequest();
            }


        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, GetAllRoomsDto room)
        {
            var addedroom = room.Adapt<Room>();
            var updatedCat = await RoomService.GetById(id);
            if (room != null)
            {
                var all = await RoomService.Update(addedroom);
                await RoomService.SaveChangesAsync();
                return Ok(all);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var DeletedCat = await RoomService.GetById(id);
            RoomService.DeleteAsync(DeletedCat);
            await RoomService.SaveChangesAsync();
            return Ok();

        }

    }
}
