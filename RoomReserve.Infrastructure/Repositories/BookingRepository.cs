using Microsoft.EntityFrameworkCore;
using RoomReserve.Core.Entities;
using RoomReserve.Core.Interfaces.Repositories;
using RoomReserve.Infrastructure.DBContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RoomReserve.Contracts.Enums;

namespace RoomReserve.Infrastructure.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly RoomReserveDbContext _context;

        public BookingRepository(RoomReserveDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Booking booking)
        {
            await _context.Bookings.AddAsync(booking);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Booking>> GetBookingsForDateRangeAsync(DateTime start, DateTime end)
        {
            return await _context.Bookings
                .Include(b => b.Room)
                .Include(b => b.Organizer)
                .Where(b => b.StartTime < end && b.EndTime > start)
                .ToListAsync();
        }

        public async Task<Booking> GetByIdAsync(int id)
        {
            return await _context.Bookings.FindAsync(id);
        }

        public async Task<IEnumerable<Booking>> GetByRoomIdAsync(int roomId)
        {
            return await _context.Bookings
                .Where(b => b.RoomId == roomId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByUserIdAsync(int userId)
        {
            return await _context.Bookings
                .Where(b => b.OrganizerUserId == userId)
                .Include(b => b.Room)
                .Include(b => b.Organizer)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetPendingApprovalsAsync()
        {
            return await _context.Bookings
                .Where(b => b.Status == BookingStatus.PendingApproval)
                .Include(b => b.Room)
                .Include(b => b.Organizer)
                .ToListAsync();
        }

        public async Task UpdateAsync(Booking booking)
        {
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime startTime, DateTime endTime, int? bookingIdToExclude = null)
        {
            var query = _context.Bookings
                .Where(b => b.RoomId == roomId &&
                            b.Status == BookingStatus.Confirmed &&
                            b.StartTime < endTime &&
                            b.EndTime > startTime);

            if (bookingIdToExclude.HasValue)
            {
                query = query.Where(b => b.BookingId != bookingIdToExclude.Value);
            }

            return !await query.AnyAsync();
        }

        public async Task<IEnumerable<Booking>> GetAllAsync()
        {
            return await _context.Bookings
                                 .Include(b => b.Room)
                                 .Include(b => b.Organizer)
                                 .ToListAsync();
        }
    }
}
