using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PCM.Web.Data;
using PCM.Web.Models;

namespace PCM.Web.Controllers
{
    [Authorize] // Ideally Admin only, but strictly requiring Authorization for now
    public class TreasuryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TreasuryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Treasury
        public async Task<IActionResult> Index()
        {
            var transactions = await _context.Transactions
                .Include(t => t.Category)
                .Include(t => t.CreatedByUser)
                .OrderByDescending(t => t.Date)
                .ToListAsync();

            var totalIncome = transactions.Where(t => t.Category?.Type == CategoryType.Income).Sum(t => t.Amount);
            var totalExpense = transactions.Where(t => t.Category?.Type == CategoryType.Expense).Sum(t => t.Amount);
            var balance = totalIncome - totalExpense;

            ViewBag.TotalIncome = totalIncome;
            ViewBag.TotalExpense = totalExpense;
            ViewBag.Balance = balance;

            return View(transactions);
        }

        // GET: Treasury/Create
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // POST: Treasury/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Description,Amount,Date,CategoryId")] Transaction transaction)
        {
            // Set current user
            var user = _context.Users.FirstOrDefault(u => u.UserName == User.Identity!.Name);
            if (user != null)
            {
                transaction.CreatedByUserId = user.Id;
            }

            if (ModelState.IsValid)
            {
                _context.Add(transaction);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", transaction.CategoryId);
            return View(transaction);
        }

        // Categories Management accessible via Treasury
        public async Task<IActionResult> Categories()
        {
            return View(await _context.Categories.ToListAsync());
        }

        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory([Bind("Id,Name,Type")] Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Categories));
            }
            return View(category);
        }
    }
}
