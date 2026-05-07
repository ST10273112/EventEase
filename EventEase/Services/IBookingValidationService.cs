namespace EventEase.Services
{
    public interface IBookingValidationService
    {
        Task<bool> IsVenueAvailableAsync(
            int venueId,
            DateTime start,
            DateTime end,
            int? excludeBookingId = null);

        Task<bool> HasActiveBookingsAsync(int venueId);

        Task<bool> HasActiveBookingsForEventAsync(int eventId);
    }
}