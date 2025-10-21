namespace BloodConnect.Models.ViewModel
{
    public class DonorStatistics
    {
        
            public int TotalDonors { get; set; }
            public int ActiveDonors { get; set; }
            public int EligibleDonors { get; set; }
            public int DonationsThisMonth { get; set; }
            public int DonationsThisYear { get; set; }
            public Dictionary<Models.BloodGroup, int> DonorsByBloodGroup { get; set; }
                = new Dictionary<Models.BloodGroup, int>();
        }

        public class DonationStatistics
        {
            public int TotalDonations { get; set; }
            public int CompletedDonations { get; set; }
            public int ScheduledDonations { get; set; }
            public int DonationsThisMonth { get; set; }
            public int DonationsThisYear { get; set; }
            public Dictionary<Models.BloodGroup, int> DonationsByBloodGroup { get; set; }
                = new Dictionary<Models.BloodGroup, int>();
            public List<TopDonor> TopDonors { get; set; } = new List<TopDonor>();
        }

        public class TopDonor
        {
            public string DonorName { get; set; }
            public int TotalDonations { get; set; }
            public Models.BloodGroup BloodGroup { get; set; }
        }

        public class InventoryStatistics
        {
            public int TotalBloodUnits { get; set; }
            public int AvailableUnits { get; set; }
            public int UsedUnits { get; set; }
            public int ExpiredUnits { get; set; }
            public int UnitsNearExpiry { get; set; }
            public Dictionary<Models.BloodGroup, int> UnitsByBloodGroup { get; set; }
                = new Dictionary<Models.BloodGroup, int>();
            public List<ExpiringBloodUnit> ExpiringUnits { get; set; } = new List<ExpiringBloodUnit>();
        }

        public class ExpiringBloodUnit
        {
            public string BloodUnitNumber { get; set; }
            public Models.BloodGroup BloodGroup { get; set; }
            public DateTime ExpirationDate { get; set; }
            public int DaysUntilExpiry { get; set; }
        }

        public class RecipientStatistics
        {
            public int TotalRecipients { get; set; }
            public int ActiveRequests { get; set; }
            public int FulfilledRequests { get; set; }
            public int PendingRequests { get; set; }
            public int CriticalRequests { get; set; }
            public Dictionary<Models.BloodGroup, int> RequestsByBloodGroup { get; set; }
                = new Dictionary<Models.BloodGroup, int>();
        }

        public class DashboardViewModel
        {
            public Donor
        }
}
