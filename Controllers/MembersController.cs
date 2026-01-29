using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCM.Web.Data;
using PCM.Web.Models;

namespace PCM.Web.Controllers
{
    [Authorize]
    public class MembersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MembersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Members
        public async Task<IActionResult> Index()
        {
            var members = await _userManager.Users.OrderByDescending(u => u.DuprRank).ToListAsync();
            return View(members);
        }

        // GET: Members/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _userManager.FindByIdAsync(id);
            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        // GET: Members/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Security check: Only allow users to edit themselves unless Admin
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null || (currentUser.Id != id && !User.IsInRole("Admin")))
            {
                return Forbid();
            }

            var member = await _userManager.FindByIdAsync(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,FullName,PhoneNumber,AvatarUrl")] ApplicationUser model)
        {
            var member = await _userManager.FindByIdAsync(id);
            if (member == null)
            {
                return NotFound();
            }

             // Security check
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null || (currentUser.Id != id && !User.IsInRole("Admin")))
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                member.FullName = model.FullName;
                member.PhoneNumber = model.PhoneNumber;
                member.AvatarUrl = model.AvatarUrl;

                await _userManager.UpdateAsync(member);
                return RedirectToAction(nameof(Details), new { id = member.Id });
            }
            return View(member);
        }
    }
}
