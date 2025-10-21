using System.Diagnostics;
using BloodConnect.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodConnect.Controllers

{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // Dashboard statistics
            ViewBag.TotalDonors = await _context.Donors.CountAsync();
            ViewBag.TotalDonations = await _context.BloodDonations.CountAsync();
            ViewBag.PendingRecipients = await _context.Recipients.CountAsync(r => r.Status == "Pending");

            // Blood inventory summary
            var inventorySummary = await _context.BloodInventory
                .Where(i => i.ExpirationDate >= DateTime.Now)
                .GroupBy(i => i.BloodType)
                .Select(g => new
                {
                    BloodType = g.Key,
                    TotalQuantity = g.Sum(i => i.Quantity),
                    UnitsCount = g.Count()
                })
                .ToListAsync();

            ViewBag.InventorySummary = inventorySummary;

            // Recent donations
            var recentDonations = await _context.BloodDonations
                .Include(d => d.Donor)
                .OrderByDescending(d => d.DonationDate)
                .Take(5)
                .ToListAsync();

            ViewBag.RecentDonations = recentDonations;

            // Expiring soon (within 7 days)
            var expiringSoon = await _context.BloodInventory
                .Where(i => i.ExpirationDate >= DateTime.Now && i.ExpirationDate <= DateTime.Now.AddDays(7))
                .OrderBy(i => i.ExpirationDate)
                .ToListAsync();

            ViewBag.ExpiringSoon = expiringSoon;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}