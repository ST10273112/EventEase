using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;
using EventEase.Services;

namespace EventEase.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBlobService _blobService;
        private readonly IBookingValidationService _validationService;

        public EventsController(
            ApplicationDbContext context,
            IBlobService blobService,
            IBookingValidationService validationService)
        {
            _context = context;
            _blobService = blobService;
            _validationService = validationService;
        }

        // GET: Events
        public async Task<IActionResult> Index()
        {
            return View(await _context.Events.ToListAsync());
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var evt = await _context.Events
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (evt == null)
                return NotFound();

            return View(evt);
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("EventID,Name,StartDate,EndDate,ImageFile")]
            Event evt)
        {
            if (evt.EndDate <= evt.StartDate)
            {
                ModelState.AddModelError(
                    "",
                    "End date must be after start date.");
            }

            if (ModelState.IsValid)
            {
                if (evt.ImageFile != null)
                {
                    evt.ImageUrl =
                        await _blobService.UploadAsync(
                            evt.ImageFile,
                            "event-images");
                }

                _context.Add(evt);

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Event created successfully.";

                return RedirectToAction(nameof(Index));
            }

            return View(evt);
        }

        // GET: Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var evt = await _context.Events.FindAsync(id);

            if (evt == null)
                return NotFound();

            return View(evt);
        }

        // POST: Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("EventID,Name,StartDate,EndDate,ImageUrl,ImageFile")]
            Event evt)
        {
            if (id != evt.EventID)
                return NotFound();

            if (evt.EndDate <= evt.StartDate)
            {
                ModelState.AddModelError(
                    "",
                    "End date must be after start date.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (evt.ImageFile != null)
                    {
                        evt.ImageUrl =
                            await _blobService.UploadAsync(
                                evt.ImageFile,
                                "event-images");
                    }

                    _context.Update(evt);

                    await _context.SaveChangesAsync();

                    TempData["Success"] =
                        "Event updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(evt.EventID))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(evt);
        }

        // GET: Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var evt = await _context.Events
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (evt == null)
                return NotFound();

            if (evt.Bookings.Any())
            {
                ViewBag.ErrorMessage =
                    "Cannot delete event with active bookings.";
            }

            return View(evt);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool hasBookings =
                await _validationService
                .HasActiveBookingsForEventAsync(id);

            if (hasBookings)
            {
                TempData["Error"] =
                    "Cannot delete event with active bookings.";

                return RedirectToAction(nameof(Index));
            }

            var evt = await _context.Events.FindAsync(id);

            if (evt != null)
            {
                _context.Events.Remove(evt);

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Event deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(int id)
        {
            return _context.Events.Any(
                e => e.EventID == id);
        }
    }
}