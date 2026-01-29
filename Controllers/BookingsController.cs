using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PCM.Web.Data;
using PCM.Web.Models;

namespace PCM.Web.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Bookings
        public async Task<IActionResult> Index(DateTime? date)
        {
            var selectedDate = date?.Date ?? DateTime.Today;
            
            var bookings = await _context.Bookings
                .Include(b => b.Court)
                .Include(b => b.User)
                .Where(b => b.StartTime.Date == selectedDate)
                .OrderBy(b => b.StartTime)
                .ToListAsync();

            ViewData["SelectedDate"] = selectedDate;
            ViewData["Courts"] = await _context.Courts.ToListAsync();
            
            return View(bookings);
        }

        // GET: Bookings/Create
        public IActionResult Create(int? courtId, DateTime? startTime)
        {
            ViewData["CourtId"] = new SelectList(_context.Courts, "Id", "Name", courtId);
            ViewData["DefaultDate"] = startTime ?? DateTime.Now.AddMinutes(30 - DateTime.Now.Minute % 30); // Round to next 30 min
            
            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CourtId,StartTime,EndTime,Notes")] Booking booking)
        {
            // Identity
            var user = await _userManager.GetUserAsync(User);
            if (user != null) booking.UserId = user.Id;

            // Basic Validation
            if (booking.EndTime <= booking.StartTime)
            {
                ModelState.AddModelError("EndTime", "Thời gian kết thúc phải lớn hơn thời gian bắt đầu.");
            }

            // Conflict Validation
            if (ModelState.IsValid)
            {
                bool isConflict = await _context.Bookings.AnyAsync(b =>
                    b.CourtId == booking.CourtId &&
                    b.StartTime < booking.EndTime && 
                    booking.StartTime < b.EndTime
                );

                if (isConflict)
                {
                    ModelState.AddModelError("", "Khung giờ này đã bị trùng lịch! Vui lòng chọn giờ khác.");
                }
                else 
                {
                    _context.Add(booking);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index), new { date = booking.StartTime.Date });
                }
            }
            
            ViewData["CourtId"] = new SelectList(_context.Courts, "Id", "Name", booking.CourtId);
            return View(booking);
        }

        // Actions to delete/cancel booking if owner or admin
        public async Task<IActionResult> Cancel(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user.Id != booking.UserId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { date = booking.StartTime.Date });
        }
    }
}
