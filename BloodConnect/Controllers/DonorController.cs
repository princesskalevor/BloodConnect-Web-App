using BloodConnect.Controllers;
using BloodConnect.Models;
using BloodConnect.Models.BloodDonationSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodConnect.Controllers
{
    public class DonorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFeatureFlagService _featureFlagService;

        public DonorController(ApplicationDbContext context, IFeatureFlagService featureFlagService)
        {
            _context = context;
            _featureFlagService = featureFlagService;
        }

        // GET: Donor
        public IActionResult Index()
        {
            var donors = _context.Donors.ToList();
            return View(donors);
        }

        // GET: Donor/Create
        public IActionResult Create()
        {
            if (!_featureFlagService.IsEnabled(FeatureFlagController.DonorRegistration))
            {
                TempData["Error"] = "Donor registration is currently disabled.";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        // POST: Donor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Donor donor)
        {
            if (!_featureFlagService.IsEnabled(FeatureFlagController.DonorRegistration))
            {
                TempData["Error"] = "Donor registration is currently disabled.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                _context.Donors.Add(donor);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(donor);
        }

        // GET: Donor/Details/5
        public IActionResult Details(int id)
        {
            var donor = _context.Donors.Find(id);
            if (donor == null)
            {
                return NotFound();
            }

            ViewBag.ShowMedicalHistory = _featureFlagService.IsEnabled(FeatureFlagController.DonorMedicalHistory);
            return View(donor);
        }

        // GET: Donor/Edit/5
        public IActionResult Edit(int id)
        {
            var donor = _context.Donors.Find(id);
            if (donor == null)
            {
                return NotFound();
            }
            return View(donor);
        }

        // POST: Donor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Donor donor)
        {
            if (id != donor.DonorId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(donor);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(donor);
        }
    }
}
