// RoomReserve.Application/Features/RecurringBookings/Commands/ApproveRecurringBookingCommandHandler.cs
using MediatR;
using RoomReserve.Contracts.Services.Commands.RecurringBookings;
using RoomReserve.Core.Entities;
using RoomReserve.Core.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using RoomReserve.Contracts.Enums;

namespace RoomReserve.Application.Features.RecurringBookings.Commands
{
    public class ApproveRecurringBookingCommandHandler : IRequestHandler<ApproveRecurringBookingCommand, ApproveRecurringBookingResult>
    {
        private readonly IRecurringBookingRepository _recurringBookingRepository;
        private readonly IBookingRepository _bookingRepository;

        public ApproveRecurringBookingCommandHandler(IRecurringBookingRepository recurringBookingRepository, IBookingRepository bookingRepository)
        {
            _recurringBookingRepository = recurringBookingRepository;
        }

        public async Task<ApproveRecurringBookingResult> Handle(ApproveRecurringBookingCommand request, CancellationToken cancellationToken)
        {
            var recurringBooking = await _recurringBookingRepository.GetByIdAsync(request.RecurringBookingId);
            if (recurringBooking == null)
            {
                return new ApproveRecurringBookingResult { IsSuccess = false, Message = "Recurring booking series not found." };
            }

            if (recurringBooking.SeriesStartDate < DateTime.UtcNow)
            {
                return new ApproveRecurringBookingResult { IsSuccess = false, Message = "Cannot approve a recurring booking series for a room in the past." };
            }

            recurringBooking.Status = BookingStatus.Confirmed;

            var newBookings = new List<Booking>();
            var conflictingDates = new List<DateTime>();

            var currentDate = recurringBooking.SeriesStartDate;
            while (currentDate <= recurringBooking.SeriesEndDate)
            {
                var bookingStartTime = currentDate.Date + recurringBooking.StartTime;
                var bookingEndTime = currentDate.Date + recurringBooking.EndTime;

                if (await _bookingRepository.IsRoomAvailableAsync(recurringBooking.RoomId, bookingStartTime, bookingEndTime))
                {
                    newBookings.Add(new Booking
                    {
                        Title = recurringBooking.Title,
                        StartTime = bookingStartTime,
                        EndTime = bookingEndTime,
                        AttendeeEmails = recurringBooking.AttendeeEmails,
                        RoomId = recurringBooking.RoomId,
                        OrganizerUserId = recurringBooking.OrganizerUserId,
                        Status = BookingStatus.Confirmed,
                        RecurringBookingId = recurringBooking.RecurringBookingId
                    });
                }
                else
                {
                    conflictingDates.Add(currentDate);
                }

                currentDate = recurringBooking.RecurrenceType switch
                {
                    RecurrenceType.Daily => currentDate.AddDays(1),
                    RecurrenceType.Weekly => currentDate.AddDays(7),
                    RecurrenceType.Monthly => currentDate.AddMonths(1),
                    _ => throw new ArgumentOutOfRangeException()
                };
            }

            if (!newBookings.Any())
            {
                recurringBooking.Status = BookingStatus.Denied;
                await _recurringBookingRepository.UpdateAsync(recurringBooking);
                return new ApproveRecurringBookingResult { IsSuccess = false, Message = "No available slots found for the recurring booking request. The series has been denied." };
            }

            foreach (var booking in newBookings)
            {
                await _bookingRepository.AddAsync(booking);
            }

            await _recurringBookingRepository.UpdateAsync(recurringBooking);

            if (conflictingDates.Any())
            {
                return new ApproveRecurringBookingResult
                {
                    IsSuccess = true,
                    Message = "Recurring booking series approved, but some dates were unavailable and have been skipped.",
                    ConflictingDates = conflictingDates.Select(d => d.ToShortDateString()).ToList()
                };
            }

            return new ApproveRecurringBookingResult { IsSuccess = true, Message = "Recurring booking series approved successfully." };
        }
    }
}
