namespace BloodConnect.Services
{
  
    
        public class MatchingService : IMatchingService
        {
            private readonly ApplicationDbContext _context;

            public MatchingService(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<List<BloodInventory>> FindMatchingBloodUnitsAsync(string bloodType, decimal quantityNeeded)
            {
                var compatibleTypes = GetCompatibleBloodTypes(bloodType);

                var matchingUnits = await _context.BloodInventory
                    .Where(bi => compatibleTypes.Contains(bi.BloodType) &&
                                bi.ExpirationDate > DateTime.Now &&
                                bi.Quantity > 0)
                    .OrderBy(bi => bi.ExpirationDate)
                    .ToListAsync();

                return matchingUnits;
            }

            public bool CanDonateBlood(string donorBloodType, string recipientBloodType)
            {
                var compatibleTypes = GetCompatibleBloodTypes(recipientBloodType);
                return compatibleTypes.Contains(donorBloodType);
            }

            public List<string> GetCompatibleBloodTypes(string recipientBloodType)
            {
                // Blood compatibility rules
                var compatibilityMap = new Dictionary<string, List<string>>
            {
                { "A+", new List<string> { "A+", "A-", "O+", "O-" } },
                { "A-", new List<string> { "A-", "O-" } },
                { "B+", new List<string> { "B+", "B-", "O+", "O-" } },
                { "B-", new List<string> { "B-", "O-" } },
                { "AB+", new List<string> { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" } },
                { "AB-", new List<string> { "A-", "B-", "AB-", "O-" } },
                { "O+", new List<string> { "O+", "O-" } },
                { "O-", new List<string> { "O-" } }
            };

                return compatibilityMap.ContainsKey(recipientBloodType)
                    ? compatibilityMap[recipientBloodType]
                    : new List<string>();
            }
        }
    }

