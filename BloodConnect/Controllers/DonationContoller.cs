using BloodConnect.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodConnect.Controllers
{
   
    
        public class DonorController : Controller
        {
            private readonly ApplicationDbContext _context;
            private readonly IEmailService _emailService;

            public DonorController(ApplicationDbContext context, IEmailService emailService)
            {
                _context = context;
                _emailService = emailService;
            }

            // GET: Donor
            public async Task<IActionResult> Index(string searchString, string sortOrder)
            {
                ViewData["CurrentFilter"] = searchString;
                ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
                ViewData["EmailSortParm"] = sortOrder == "Email" ? "email_desc" : "Email";

                var donors = from d in _context.Donors
                             select d;

                // Search functionality
                if (!String.IsNullOrEmpty(searchString))
                {
                    donors = donors.Where(d => d.Name.Contains(searchString)
                                           || d.Email.Contains(searchString)
                                           || d.ContactInfo.Contains(searchString));
                }

                // Sorting
                switch (sortOrder)
                {
                    case "name_desc":
                        donors = donors.OrderByDescending(d => d.Name);
                        break;
                    case "Email":
                        donors = donors.OrderBy(d => d.Email);
                        break;
                    case "email_desc":
                        donors = donors.OrderByDescending(d => d.Email);
                        break;
                    default:
                        donors = donors.OrderBy(d => d.Name);
                        break;
                }

                return View(await donors.AsNoTracking().ToListAsync());
            }

            // GET: Donor/Details/5
            public async Task<IActionResult> Details(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                var donor = await _context.Donors
                    .Include(d => d.BloodDonations)
                    .FirstOrDefaultAsync(m => m.DonorID == id);

                if (donor == null)
                {
                    return NotFound();
                }

                return View(donor);
            }

            // GET: Donor/Create
            public IActionResult Create()
            {
                return View();
            }

            // POST: Donor/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create([Bind("DonorID,Name,ContactInfo,Email,MedicalHistory")] Donor donor)
            {
                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Add(donor);
                        await _context.SaveChangesAsync();

                        // Send welcome email
                        try
                        {
                            await _emailService.SendEmailAsync(
                                donor.Email,
                                "Welcome to BloodConnect",
                                $"<h2>Welcome {donor.Name}!</h2><p>Thank you for registering as a blood donor. Your generosity will help save lives!</p>"
                            );
                        }
                        catch (Exception ex)
                        {
                            // Log email error but don't fail the registration
                            ViewBag.EmailWarning = "Donor registered successfully, but welcome email could not be sent.";
                        }

                        TempData["SuccessMessage"] = "Donor registered successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateException ex)
                    {
                        if (ex.InnerException?.Message.Contains("UNIQUE") == true)
                        {
                            ModelState.AddModelError("Email", "This email address is already registered.");
                        }
                        else
                        {
                            ModelState.AddModelError("", "Unable to save changes. Please try again.");
                        }
                    }
                }
                return View(donor);
            }

            // GET: Donor/Edit/5
            public async Task<IActionResult> Edit(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                var donor = await _context.Donors.FindAsync(id);
                if (donor == null)
                {
                    return NotFound();
                }
                return View(donor);
            }

            // POST: Donor/Edit/5
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit(int id, [Bind("DonorID,Name,ContactInfo,Email,MedicalHistory")] Donor donor)
            {
                if (id != donor.DonorID)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(donor);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Donor information updated successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!DonorExists(donor.DonorID))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                    catch (DbUpdateException ex)
                    {
                        if (ex.InnerException?.Message.Contains("UNIQUE") == true)
                        {
                            ModelState.AddModelError("Email", "This email address is already registered.");
                        }
                        else
                        {
                            ModelState.AddModelError("", "Unable to save changes. Please try again.");
                        }
                    }
                }
                return View(donor);
            }

            // GET: Donor/Delete/5
            public async Task<IActionResult> Delete(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                var donor = await _context.Donors
                    .Include(d => d.BloodDonations)
                    .FirstOrDefaultAsync(m => m.DonorID == id);

                if (donor == null)
                {
                    return NotFound();
                }

                return View(donor);
            }

            // POST: Donor/Delete/5
            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                var donor = await _context.Donors.FindAsync(id);
                if (donor != null)
                {
                    _context.Donors.Remove(donor);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Donor deleted successfully!";
                }

                return RedirectToAction(nameof(Index));
            }

            private bool DonorExists(int id)
            {
                return _context.Donors.Any(e => e.DonorID == id);
            }
        }
    }
}
