using BloodConnect.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodConnect.Controllers

{
    public class FeatureFlagController : Controller
    {
        private readonly IFeatureFlagService _featureFlagService;
        private readonly ApplicationDbContext _context;

        public FeatureFlagController(IFeatureFlagService featureFlagService, ApplicationDbContext context)
        {
            _featureFlagService = featureFlagService;
            _context = context;
        }

        // GET: FeatureFlag
        public IActionResult Index()
        {
            var flags = _context.FeatureFlags.ToList();
            return View(flags);
        }

        // GET: FeatureFlag/Edit/5
        public IActionResult Edit(int id)
        {
            var flag = _context.FeatureFlags.Find(id);
            if (flag == null)
            {
                return NotFound();
            }
            return View(flag);
        }

        // POST: FeatureFlag/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, FeatureFlagConfig featureFlag)
        {
            if (id != featureFlag.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                featureFlag.LastModified = DateTime.UtcNow;
                _context.Update(featureFlag);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(featureFlag);
        }

        // POST: FeatureFlag/Toggle/5
        [HttpPost]
        public IActionResult Toggle(int id)
        {
            var flag = _context.FeatureFlags.Find(id);
            if (flag == null)
            {
                return NotFound();
            }

            flag.IsEnabled = !flag.IsEnabled;
            flag.LastModified = DateTime.UtcNow;
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
