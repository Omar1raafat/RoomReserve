// RoomReserve.Infrastructure/Repositories/RecurringBookingRepository.cs
using Microsoft.EntityFrameworkCore;
using RoomReserve.Core.Entities;
using RoomReserve.Core.Interfaces.Repositories;
using RoomReserve.Infrastructure.DBContexts;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RoomReserve.Contracts.Enums;

namespace RoomReserve.Infrastructure.Repositories
{
    public class RecurringBookingRepository : IRecurringBookingRepository
    {
        private readonly RoomReserveDbContext _context;

        public RecurringBookingRepository(RoomReserveDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RecurringBooking recurringBooking)
        {
            await _context.RecurringBookings.AddAsync(recurringBooking);
            await _context.SaveChangesAsync();
        }

        public async Task<RecurringBooking> GetByIdAsync(int id)
        {
            return await _context.RecurringBookings.FindAsync(id);
        }

        public async Task<IEnumerable<RecurringBooking>> GetPendingApprovalsAsync()
        {
            return await _context.RecurringBookings
                .AsNoTracking()
                .Include(rb => rb.Organizer)
                .Include(rb => rb.Room)
                .Where(rb => rb.Status == BookingStatus.PendingApproval)
                .OrderBy(rb => rb.SeriesStartDate)
                .ToListAsync();
        }

        public async Task UpdateAsync(RecurringBooking recurringBooking)
        {
            _context.RecurringBookings.Update(recurringBooking);
            await _context.SaveChangesAsync();
        }
    }
}
