using Microsoft.EntityFrameworkCore;
using RoomReserve.Core.Entities;
using RoomReserve.Core.Interfaces.Repositories;
using RoomReserve.Infrastructure.DBContexts;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RoomReserve.Infrastructure.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private readonly RoomReserveDbContext _context;

        public RoomRepository(RoomReserveDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Room room)
        {
            await _context.Rooms.AddAsync(room);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room != null)
            {
                _context.Rooms.Remove(room);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Room>> GetAllAsync()
        {
            return await _context.Rooms.ToListAsync();
        }

        public async Task<Room> GetByIdAsync(int id)
        {
            return await _context.Rooms.FindAsync(id);
        }

        public async Task UpdateAsync(Room room)
        {
            _context.Rooms.Update(room);
            await _context.SaveChangesAsync();
        }
    }
}
