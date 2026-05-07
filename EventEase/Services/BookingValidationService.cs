using Microsoft.EntityFrameworkCore;
using EventEase.Data;

namespace EventEase.Services
{
    public class BookingValidationService : IBookingValidationService
    {
        private readonly ApplicationDbContext _context;

        public BookingValidationService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // Check if venue is already booked
        public async Task<bool> IsVenueAvailableAsync(
            int venueId,
            DateTime start,
            DateTime end,
            int? excludeBookingId = null)
        {
            var overlappingBookings =
                await _context.Bookings
                .Where(b => b.VenueID == venueId)
                .Where(b => b.BookingID != excludeBookingId)
                .Where(b =>
                    b.StartDate < end &&
                    b.EndDate > start)
                .AnyAsync();

            return !overlappingBookings;
        }

        // Venue delete protection
        public async Task<bool> HasActiveBookingsAsync(int venueId)
        {
            return await _context.Bookings
                .AnyAsync(b => b.VenueID == venueId);
        }

        // Event delete protection
        public async Task<bool> HasActiveBookingsForEventAsync(int eventId)
        {
            return await _context.Bookings
                .AnyAsync(b => b.EventID == eventId);
        }
    }
}