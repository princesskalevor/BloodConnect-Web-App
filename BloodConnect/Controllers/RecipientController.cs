using BloodConnect.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodConnect.Controllers

{
    public class RecipientController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMatchingService _matchingService;
        private readonly IEmailService _emailService;

        public RecipientController(ApplicationDbContext context, IMatchingService matchingService, IEmailService emailService)
        {
            _context = context;
            _matchingService = matchingService;
            _emailService = emailService;
        }

        // GET: Recipient
        public async Task<IActionResult> Index(string statusFilter)
        {
            ViewData["StatusFilter"] = statusFilter;

            var recipients = _context.Recipients.AsQueryable();

            if (!String.IsNullOrEmpty(statusFilter))
            {
                recipients = recipients.Where(r => r.Status == statusFilter);
            }

            var recipientList = await recipients
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            ViewBag.Statuses = new[] { "Pending", "Fulfilled", "Cancelled" };

            return View(recipientList);
        }

        // GET: Recipient/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipient = await _context.Recipients
                .FirstOrDefaultAsync(m => m.RecipientID == id);

            if (recipient == null)
            {
                return NotFound();
            }

            // Find matching blood units
            var matchingUnits = await _matchingService.FindMatchingBloodUnitsAsync(
                recipient.BloodType,
                recipient.QuantityRequired
            );

            ViewBag.MatchingUnits = matchingUnits;

            return View(recipient);
        }

        // GET: Recipient/Create
        public IActionResult Create()
        {
            ViewData["BloodTypes"] = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            return View();
        }

        // POST: Recipient/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RecipientID,Name,BloodType,QuantityRequired")] Recipient recipient)
        {
            if (ModelState.IsValid)
            {
                recipient.RequestDate = DateTime.Now;
                recipient.Status = "Pending";

                _context.Add(recipient);
                await _context.SaveChangesAsync();

                // Check for matching blood units
                var matchingUnits = await _matchingService.FindMatchingBloodUnitsAsync(
                    recipient.BloodType,
                    recipient.QuantityRequired
                );

                if (matchingUnits.Any())
                {
                    TempData["SuccessMessage"] = $"Recipient registered successfully! Found {matchingUnits.Count} matching blood unit(s).";
                }
                else
                {
                    TempData["WarningMessage"] = "Recipient registered, but no matching blood units are currently available.";
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["BloodTypes"] = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            return View(recipient);
        }

        // GET: Recipient/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipient = await _context.Recipients.FindAsync(id);
            if (recipient == null)
            {
                return NotFound();
            }

            ViewData["BloodTypes"] = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            ViewData["Statuses"] = new[] { "Pending", "Fulfilled", "Cancelled" };
            return View(recipient);
        }

        // POST: Recipient/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RecipientID,Name,BloodType,QuantityRequired,RequestDate,Status")] Recipient recipient)
        {
            if (id != recipient.RecipientID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(recipient);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Recipient information updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecipientExists(recipient.RecipientID))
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
            ViewData["Statuses"] = new[] { "Pending", "Fulfilled", "Cancelled" };
            return View(recipient);
        }

        // GET: Recipient/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipient = await _context.Recipients
                .FirstOrDefaultAsync(m => m.RecipientID == id);

            if (recipient == null)
            {
                return NotFound();
            }

            return View(recipient);
        }

        // POST: Recipient/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recipient = await _context.Recipients.FindAsync(id);
            if (recipient != null)
            {
                _context.Recipients.Remove(recipient);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Recipient deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Recipient/FindMatch/5
        public async Task<IActionResult> FindMatch(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipient = await _context.Recipients.FindAsync(id);
            if (recipient == null)
            {
                return NotFound();
            }

            var matchingUnits = await _matchingService.FindMatchingBloodUnitsAsync(
                recipient.BloodType,
                recipient.QuantityRequired
            );

            ViewBag.Recipient = recipient;
            return View(matchingUnits);
        }

        private bool RecipientExists(int id)
        {
            return _context.Recipients.Any(e => e.RecipientID == id);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BloodDonationSystem.Models;

namespace BloodDonationSystem.Controllers
{
    public class RecipientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RecipientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Recipients
        public async Task<IActionResult> Index(string searchString, string bloodGroup, string sortOrder)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentBloodGroup"] = bloodGroup;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";

            var recipients = from r in _context.Recipients.Include(r => r.BloodRequests) select r;

            // Search filter
            if (!String.IsNullOrEmpty(searchString))
            {
                recipients = recipients.Where(r => r.FirstName.Contains(searchString)
                                       || r.LastName.Contains(searchString)
                                       || r.Email.Contains(searchString)
                                       || r.PhoneNumber.Contains(searchString)
                                       || r.HospitalName.Contains(searchString));
            }

            // Blood group filter
            if (!String.IsNullOrEmpty(bloodGroup))
            {
                if (Enum.TryParse<BloodGroup>(bloodGroup, out var bloodGroupEnum))
                {
                    recipients = recipients.Where(r => r.BloodGroup == bloodGroupEnum);
                }
            }

            // Sorting
            recipients = sortOrder switch
            {
                "name_desc" => recipients.OrderByDescending(r => r.LastName),
                "Date" => recipients.OrderBy(r => r.RegistrationDate),
                "date_desc" => recipients.OrderByDescending(r => r.RegistrationDate),
                _ => recipients.OrderBy(r => r.LastName),
            };

            return View(await recipients.AsNoTracking().ToListAsync());
        }

        // GET: Recipients/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipient = await _context.Recipients
                .Include(r => r.BloodRequests)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.RecipientId == id);

            if (recipient == null)
            {
                return NotFound();
            }

            return View(recipient);
        }

        // GET: Recipients/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Recipients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,DateOfBirth,Gender,BloodGroup,Email,PhoneNumber,Address,City,State,PostalCode,HospitalName,WardNumber,AttendingDoctor,MedicalCondition,Notes")] Recipient recipient)
        {
            if (ModelState.IsValid)
            {
                recipient.RegistrationDate = DateTime.Now;
                _context.Add(recipient);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Recipient {recipient.FullName} has been successfully registered!";
                return RedirectToAction(nameof(Index));
            }
            return View(recipient);
        }

        // GET: Recipients/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipient = await _context.Recipients.FindAsync(id);
            if (recipient == null)
            {
                return NotFound();
            }
            return View(recipient);
        }

        // POST: Recipients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RecipientId,FirstName,LastName,DateOfBirth,Gender,BloodGroup,Email,PhoneNumber,Address,City,State,PostalCode,HospitalName,WardNumber,AttendingDoctor,MedicalCondition,Notes")] Recipient recipient)
        {
            if (id != recipient.RecipientId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingRecipient = await _context.Recipients
                        .AsNoTracking()
                        .FirstOrDefaultAsync(r => r.RecipientId == id);

                    if (existingRecipient == null)
                    {
                        return NotFound();
                    }

                    recipient.RegistrationDate = existingRecipient.RegistrationDate;

                    _context.Update(recipient);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Recipient {recipient.FullName} has been successfully updated!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecipientExists(recipient.RecipientId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(recipient);
        }

        // GET: Recipients/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipient = await _context.Recipients
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.RecipientId == id);

            if (recipient == null)
            {
                return NotFound();
            }

            return View(recipient);
        }

        // POST: Recipients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recipient = await _context.Recipients.FindAsync(id);
            if (recipient != null)
            {
                _context.Recipients.Remove(recipient);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Recipient {recipient.FullName} has been successfully deleted!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool RecipientExists(int id)
        {
            return _context.Recipients.Any(e => e.RecipientId == id);
        }
    }
}