using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;
using EventEase.Services;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBookingValidationService _validationService;

        public BookingsController(ApplicationDbContext context, IBookingValidationService validationService)
        {
            _context = context;
            _validationService = validationService;
        }

        // GET: Bookings (with search)
        public async Task<IActionResult> Index(string searchString)
        {
            var bookings = _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                if (int.TryParse(searchString, out int bookingId))
                {
                    bookings = bookings.Where(b => b.BookingID == bookingId);
                }
                else
                {
                    bookings = bookings.Where(b =>
                        (b.Event != null && b.Event.Name.Contains(searchString)) ||
                        (b.Venue != null && b.Venue.Name.Contains(searchString)) ||
                        b.CustomerName.Contains(searchString));
                }
            }

            return View(await bookings.ToListAsync());
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingID == id);
            return booking == null ? NotFound() : View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            // Validate date order
            if (booking.EndDate <= booking.StartDate)
                ModelState.AddModelError("", "End date must be after start date.");

            if (ModelState.IsValid)
            {
                // Double-booking validation
                bool isAvailable = await _validationService.IsVenueAvailableAsync(
                    booking.VenueID, booking.StartDate, booking.EndDate);

                if (!isAvailable)
                {
                    ModelState.AddModelError("", "This venue is already booked for the selected date range.");
                    PopulateDropdowns(booking.EventID, booking.VenueID);
                    return View(booking);
                }

                // Set auto‑generated fields
                booking.BookingDate = DateTime.Now;
                booking.UniqueBookingRef = $"BK-{Guid.NewGuid():N}".Substring(0, 12);
                booking.Status = "Confirmed";   // Explicitly set status

                _context.Add(booking);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Booking created successfully.";
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns(booking.EventID, booking.VenueID);
            return View(booking);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            PopulateDropdowns(booking.EventID, booking.VenueID);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.BookingID) return NotFound();

            if (booking.EndDate <= booking.StartDate)
                ModelState.AddModelError("", "End date must be after start date.");

            if (ModelState.IsValid)
            {
                bool isAvailable = await _validationService.IsVenueAvailableAsync(
                    booking.VenueID, booking.StartDate, booking.EndDate, booking.BookingID);

                if (!isAvailable)
                {
                    ModelState.AddModelError("", "This venue is already booked.");
                    PopulateDropdowns(booking.EventID, booking.VenueID);
                    return View(booking);
                }

                var existing = await _context.Bookings.FindAsync(booking.BookingID);
                if (existing == null) return NotFound();

                // Update only allowed fields
                existing.EventID = booking.EventID;
                existing.VenueID = booking.VenueID;
                existing.StartDate = booking.StartDate;
                existing.EndDate = booking.EndDate;
                existing.CustomerName = booking.CustomerName;
                existing.CustomerEmail = booking.CustomerEmail;
                // Keep original BookingDate, UniqueBookingRef, and Status

                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Booking updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.BookingID)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns(booking.EventID, booking.VenueID);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingID == id);
            return booking == null ? NotFound() : View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Booking deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int id) => _context.Bookings.Any(e => e.BookingID == id);

        private void PopulateDropdowns(object? selectedEvent = null, object? selectedVenue = null)
        {
            ViewBag.EventID = new SelectList(_context.Events, "EventID", "Name", selectedEvent);
            ViewBag.VenueID = new SelectList(_context.Venues, "VenueID", "Name", selectedVenue);
        }
    }
}