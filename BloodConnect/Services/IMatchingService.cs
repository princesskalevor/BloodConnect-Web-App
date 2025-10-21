using BloodConnect.Models;

namespace BloodConnect.Services
{
    public class IMatchingService
    {using BloodConnect.Models;

namespace BloodConnect.Services
    {
        public interface IMatchingService
        {
            Task<List<BloodInventory>> FindMatchingBloodUnitsAsync(string bloodType, decimal quantityNeeded);
            bool CanDonateBlood(string donorBloodType, string recipientBloodType);
            List<string> GetCompatibleBloodTypes(string recipientBloodType);
        }
    }
}
}
