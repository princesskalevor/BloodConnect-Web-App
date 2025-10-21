using Microsoft.AspNetCore.Mvc;

namespace BloodConnect.Controllers

{
    public class BloodRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMatchingService _matchingService;
        private readonly IEmailService _emailService;

        public BloodRequestsController(ApplicationDbContext context, IMatchingService matchingService, IEmailService emailService)
        {
            _context = context;
            _matchingService = matchingService;
            _emailService = emailService;
        }

        // GET: BloodRequests
        public async Task<IActionResult> Index(string searchString, string bloodGroup, string urgency, string status, string sortOrder)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentBloodGroup"] = bloodGroup;
            ViewData["CurrentUrgency"] = urgency;
            ViewData["CurrentStatus"] = status;
            ViewData["DateSortParm"] = String.IsNullOrEmpty(sortOrder) ? "date_desc" : "";
            ViewData["UrgencySortParm"] = sortOrder == "Urgency" ? "urgency_desc" : "Urgency";

            var bloodRequests = from br in _context.BloodRequests.Include(br => br.Recipient) select br;

            // Search filter
            if (!String.IsNullOrEmpty(searchString))
            {
                bloodRequests = bloodRequests.Where(br => br.Recipient.FirstName.Contains(searchString)
                                       || br.Recipient.LastName.Contains(searchString)
                                       || br.Recipient.HospitalName.Contains(searchString));
            }

            // Blood group filter
            if (!String.IsNullOrEmpty(bloodGroup))
            {
                if (Enum.TryParse<BloodGroup>(bloodGroup, out var bloodGroupEnum))
                {
                    bloodRequests = bloodRequests.Where(br => br.BloodGroupRequired == bloodGroupEnum);
                }
            }

            // Urgency filter
            if (!String.IsNullOrEmpty(urgency))
            {
                if (Enum.TryParse<UrgencyLevel>(urgency, out var urgencyEnum))
                {
                    bloodRequests = bloodRequests.Where(br => br.UrgencyLevel == urgencyEnum);
                }
            }

            // Status filter
            if (!String.IsNullOrEmpty(status))
            {
                if (Enum.TryParse<RequestStatus>(status, out var statusEnum))
                {
                    bloodRequests = bloodRequests.Where(br => br.Status == statusEnum);
                }
            }

            // Sorting
            bloodRequests = sortOrder switch
            {
                "date_desc" => bloodRequests.OrderByDescending(br => br.RequestDate),
                "Urgency" => bloodRequests.OrderBy(br => br.UrgencyLevel),
                "urgency_desc" => bloodRequests.OrderByDescending(br => br.UrgencyLevel),
                _ => bloodRequests.OrderBy(br => br.RequestDate),
            };

            return View(await bloodRequests.AsNoTracking().ToListAsync());
        }

        // GET: BloodRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bloodRequest = await _context.BloodRequests
                .Include(br => br.Recipient)
                .Include(br => br.AllocatedBloodUnits)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.BloodRequestId == id);

            if (bloodRequest == null)
            {
                return NotFound();
            }

            return View(bloodRequest);
        }

        // GET: BloodRequests/Create
        public IActionResult Create()
        {
            ViewData["RecipientId"] = new SelectList(_context.Recipients.OrderBy(r => r.LastName), "RecipientId", "FullName");
            return View();
        }

        // POST: BloodRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RecipientId,RequestDate,BloodGroupRequired,QuantityRequiredInMl,UrgencyLevel,RequiredByDate,ReasonForRequest,Notes")] BloodRequest bloodRequest)
        {
            if (ModelState.IsValid)
            {
                bloodRequest.Status = RequestStatus.Pending;
                _context.Add(bloodRequest);
                await _context.SaveChangesAsync();

                var recipient = await _context.Recipients.FindAsync(bloodRequest.RecipientId);

                // Send notification email
                try
                {
                    await _emailService.SendBloodRequestNotificationAsync(
                        recipient.Email,
                        recipient.FullName,
                        bloodRequest.BloodGroupRequired.ToString()
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Email sending failed: {ex.Message}");
                }

                TempData["SuccessMessage"] = $"Blood request for {recipient.FullName} has been successfully created!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["RecipientId"] = new SelectList(_context.Recipients, "RecipientId", "FullName", bloodRequest.RecipientId);
            return View(bloodRequest);
        }

        // GET: BloodRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bloodRequest = await _context.BloodRequests.FindAsync(id);
            if (bloodRequest == null)
            {
                return NotFound();
            }

            ViewData["RecipientId"] = new SelectList(_context.Recipients, "RecipientId", "FullName", bloodRequest.RecipientId);
            return View(bloodRequest);
        }

        // POST: BloodRequests/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BloodRequestId,RecipientId,RequestDate,BloodGroupRequired,QuantityRequiredInMl,QuantityFulfilledInMl,UrgencyLevel,RequiredByDate,Status,ReasonForRequest,FulfilledDate,ApprovedBy,ApprovalDate,Notes")] BloodRequest bloodRequest)
        {
            if (id != bloodRequest.BloodRequestId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bloodRequest);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Blood request has been successfully updated!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BloodRequestExists(bloodRequest.BloodRequestId))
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

            ViewData["RecipientId"] = new SelectList(_context.Recipients, "RecipientId", "FullName", bloodRequest.RecipientId);
            return View(bloodRequest);
        }

        // GET: BloodRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bloodRequest = await _context.BloodRequests
                .Include(br => br.Recipient)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.BloodRequestId == id);

            if (bloodRequest == null)
            {
                return NotFound();
            }

            return View(bloodRequest);
        }

        // POST: BloodRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bloodRequest = await _context.BloodRequests.FindAsync(id);
            if (bloodRequest != null)
            {
                _context.BloodRequests.Remove(bloodRequest);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Blood request has been successfully deleted!";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: BloodRequests/FindMatch/5
        public async Task<IActionResult> FindMatch(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bloodRequest = await _context.BloodRequests
                .Include(br => br.Recipient)
                .FirstOrDefaultAsync(m => m.BloodRequestId == id);

            if (bloodRequest == null)
            {
                return NotFound();
            }

            var matchResult = await _matchingService.FindMatchingBloodUnitsAsync(
                bloodRequest.BloodGroupRequired,
                bloodRequest.QuantityRemainingInMl
            );

            ViewData["BloodRequest"] = bloodRequest;
            return View(matchResult);
        }

        // POST: BloodRequests/AllocateBlood/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AllocateBlood(int id, List<int> selectedUnits)
        {
            if (selectedUnits == null || !selectedUnits.Any())
            {
                TempData["ErrorMessage"] = "Please select at least one blood unit to allocate.";
                return RedirectToAction(nameof(FindMatch), new { id });
            }

            var success = await _matchingService.AllocateBloodUnitsAsync(id, selectedUnits);

            if (success)
            {
                TempData["SuccessMessage"] = "Blood units have been successfully allocated!";
                return RedirectToAction(nameof(Details), new { id });
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to allocate blood units. Please try again.";
                return RedirectToAction(nameof(FindMatch), new { id });
            }
        }

        // POST: BloodRequests/ConfirmFulfillment/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmFulfillment(int id, string approvedBy)
        {
            var bloodRequest = await _context.BloodRequests
                .Include(br => br.AllocatedBloodUnits)
                .FirstOrDefaultAsync(br => br.BloodRequestId == id);

            if (bloodRequest == null)
            {
                return NotFound();
            }

            // Mark all allocated blood units as Used
            foreach (var unit in bloodRequest.AllocatedBloodUnits)
            {
                unit.Status = BloodUnitStatus.Used;
                unit.UsedDate = DateTime.Now;
                _context.Update(unit);
            }

            // Update blood request status
            bloodRequest.Status = RequestStatus.Fulfilled;
            bloodRequest.FulfilledDate = DateTime.Now;
            bloodRequest.ApprovedBy = approvedBy;
            bloodRequest.ApprovalDate = DateTime.Now;

            _context.Update(bloodRequest);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Blood request has been successfully fulfilled!";
            return RedirectToAction(nameof(Details), new { id });
        }

        private bool BloodRequestExists(int id)
        {
            return _context.BloodRequests.Any(e => e.BloodRequestId == id);
        }
    }
}