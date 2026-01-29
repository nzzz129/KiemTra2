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
    public class MatchesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MatchesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Matches
        public async Task<IActionResult> Index()
        {
            var matches = await _context.Matches
                .Include(m => m.Winner)
                .Include(m => m.Loser)
                .Include(m => m.Court)
                .OrderByDescending(m => m.MatchDate)
                .ToListAsync();
            return View(matches);
        }

        // GET: Matches/Create
        public IActionResult Create()
        {
            ViewData["CourtId"] = new SelectList(_context.Courts, "Id", "Name");
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "FullName");
            return View();
        }

        // POST: Matches/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MatchDate,IsRanked,CourtId,Description,WinnerId,LoserId,ResultSummary")] Match match)
        {
            if (match.WinnerId == match.LoserId)
            {
                ModelState.AddModelError("LoserId", "Người thắng và người thua không được trùng nhau.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(match);

                // Update Rank if Ranked
                if (match.IsRanked && match.WinnerId != null && match.LoserId != null)
                {
                    var winner = await _context.Users.FindAsync(match.WinnerId);
                    var loser = await _context.Users.FindAsync(match.LoserId);

                    if (winner != null && loser != null)
                    {
                        // Simple Rank Adjustment
                        // This logic can be replaced with DUPR alg later
                        winner.DuprRank += 0.1;
                        loser.DuprRank = Math.Max(0, loser.DuprRank - 0.1);

                        _context.Update(winner);
                        _context.Update(loser);
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CourtId"] = new SelectList(_context.Courts, "Id", "Name", match.CourtId);
             ViewData["UserId"] = new SelectList(_context.Users, "Id", "FullName");
            return View(match);
        }
    }
}
