// RoomReserve.Core/Interfaces/Repositories/IRecurringBookingRepository.cs
using RoomReserve.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RoomReserve.Core.Interfaces.Repositories
{
    public interface IRecurringBookingRepository
    {
        Task<RecurringBooking> GetByIdAsync(int id);
        Task<IEnumerable<RecurringBooking>> GetPendingApprovalsAsync();
        Task AddAsync(RecurringBooking recurringBooking);
        Task UpdateAsync(RecurringBooking recurringBooking);
    }
}
