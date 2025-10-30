using Doctermanagement.Data;
using Doctermanagement.Data.Entities;
using Doctermanagement.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Doctermanagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : Controller
    {
        private readonly DoctermanagentDbContext _Rdb;
        public RoomController(DoctermanagentDbContext context)
        {
            this._Rdb = context;
            
        }
        [HttpGet]
        public async Task<IActionResult> GetRoom()
        {
            var rooms = await _Rdb.Rooms.ToListAsync();
            return Ok(rooms);
        }
        [HttpPost]
        public async Task<IActionResult> CreateRoom(RoomVM obj)
        {
            if (ModelState.IsValid)
            {
                var room = new Room
                {
                    RoomNumber = obj.RoomNumber,
                    RoomType = obj.RoomType
                };

               _Rdb.Rooms.Add(room);
                await _Rdb.SaveChangesAsync();

                return Ok(obj);
            }

            return BadRequest(ModelState);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(int id, RoomVM obj)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid Room ID.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var room = await _Rdb.Rooms.FindAsync(id);
            if (room == null)
            {
                return NotFound("Room not found.");
            }

            room.RoomNumber = obj.RoomNumber;
            room.RoomType = obj.RoomType;

            await _Rdb.SaveChangesAsync();

            return Ok(obj);
        }
         
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid Room ID.");
                }

                var room = await _Rdb.Rooms.FindAsync(id);
                if (room == null)
                {
                    return NotFound("Room not found.");
                }

                _Rdb.Rooms.Remove(room);
                await _Rdb.SaveChangesAsync();

                return Ok("Room deleted successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
    

