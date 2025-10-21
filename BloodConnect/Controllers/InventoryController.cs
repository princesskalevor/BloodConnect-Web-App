using BloodConnect.Controllers;
using BloodConnect.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodConnect.Controllers




{
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Inventory
        public async Task<IActionResult> Index(string bloodTypeFilter, bool? showExpired)
        {
            ViewData["BloodTypeFilter"] = bloodTypeFilter;
            ViewData["ShowExpired"] = showExpired;

            var inventory = _context.BloodInventory.AsQueryable();

            // Filter by blood type
            if (!String.IsNullOrEmpty(bloodTypeFilter))
            {
                inventory = inventory.Where(i => i.BloodType == bloodTypeFilter);
            }

            // Filter expired items
            if (showExpired.HasValue && !showExpired.Value)
            {
                inventory = inventory.Where(i => i.ExpirationDate >= DateTime.Now);
            }

            var inventoryList = await inventory
                .OrderBy(i => i.BloodType)
                .ThenBy(i => i.ExpirationDate)
                .ToListAsync();

            // Calculate summary statistics
            var summary = await _context.BloodInventory
                .Where(i => i.ExpirationDate >= DateTime.Now)
                .GroupBy(i => i.BloodType)
                .Select(g => new
                {
                    BloodType = g.Key,
                    TotalQuantity = g.Sum(i => i.Quantity)
                })
                .ToListAsync();

            ViewBag.Summary = summary;

            return View(inventoryList);
        }

        // GET: Inventory/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bloodInventory = await _context.BloodInventory
                .FirstOrDefaultAsync(m => m.BloodUnitID == id);

            if (bloodInventory == null)
            {
                return NotFound();
            }

            return View(bloodInventory);
        }

        // GET: Inventory/Create
        public IActionResult Create()
        {
            ViewData["BloodTypes"] = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            return View();
        }

        // POST: Inventory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BloodUnitID,BloodType,Quantity,ExpirationDate,StorageLocation")] BloodInventory bloodInventory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bloodInventory);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Blood unit added to inventory successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["BloodTypes"] = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            return View(bloodInventory);
        }

        // GET: Inventory/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bloodInventory = await _context.BloodInventory.FindAsync(id);
            if (bloodInventory == null)
            {
                return NotFound();
            }

            ViewData["BloodTypes"] = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            return View(bloodInventory);
        }

        // POST: Inventory/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BloodUnitID,BloodType,Quantity,ExpirationDate,StorageLocation")] BloodInventory bloodInventory)
        {
            if (id != bloodInventory.BloodUnitID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bloodInventory);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Blood unit updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BloodInventoryExists(bloodInventory.BloodUnitID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewData["BloodTypes"] = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            return View(bloodInventory);
        }

        // GET: Inventory/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bloodInventory = await _context.BloodInventory
                .FirstOrDefaultAsync(m => m.BloodUnitID == id);

            if (bloodInventory == null)
            {
                return NotFound();
            }

            return View(bloodInventory);
        }

        // POST: Inventory/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bloodInventory = await _context.BloodInventory.FindAsync(id);
            if (bloodInventory != null)
            {
                _context.BloodInventory.Remove(bloodInventory);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Blood unit removed from inventory!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool BloodInventoryExists(int id)
        {
            return _context.BloodInventory.Any(e => e.BloodUnitID == id);
        }
    }
}