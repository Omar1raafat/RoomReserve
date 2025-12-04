using RoomReserve.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RoomReserve.Core.Interfaces.Repositories
{
    public interface IRoomRepository
    {
        Task<Room> GetByIdAsync(int id);
        Task<IEnumerable<Room>> GetAllAsync();
        Task AddAsync(Room room);
        Task UpdateAsync(Room room);
        Task DeleteAsync(int id);
    }
}
