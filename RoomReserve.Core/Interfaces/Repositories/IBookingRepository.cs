using RoomReserve.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RoomReserve.Core.Interfaces.Repositories
{
    public interface IBookingRepository
    {
        Task<Booking> GetByIdAsync(int id);
        Task<IEnumerable<Booking>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Booking>> GetByRoomIdAsync(int roomId);
        Task<IEnumerable<Booking>> GetPendingApprovalsAsync();
        Task<IEnumerable<Booking>> GetBookingsForDateRangeAsync(DateTime start, DateTime end);
        Task AddAsync(Booking booking);
        Task UpdateAsync(Booking booking);
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime startTime, DateTime endTime, int? bookingIdToExclude = null);
        Task<IEnumerable<Booking>> GetAllAsync();
    }
}
