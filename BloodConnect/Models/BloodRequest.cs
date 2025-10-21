using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodConnect.Models
{
    public class BloodRequest

    {
        public class BloodRequest
        {
            [Key]
            public int BloodRequestId { get; set; }

            [Required]
            [Display(Name = "Recipient")]
            public int RecipientId { get; set; }

            [Required]
            [Display(Name = "Request Date")]
            [DataType(DataType.DateTime)]
            public DateTime RequestDate { get; set; } = DateTime.Now;

            [Required]
            [Display(Name = "Blood Group Required")]
            public BloodGroup BloodGroupRequired { get; set; }

            [Required]
            [Display(Name = "Quantity Required (ml)")]
            [Range(350, 5000, ErrorMessage = "Quantity must be between 350ml and 5000ml")]
            public int QuantityRequiredInMl { get; set; }

            [Display(Name = "Quantity Fulfilled (ml)")]
            public int QuantityFulfilledInMl { get; set; } = 0;

            [NotMapped]
            [Display(Name = "Quantity Remaining (ml)")]
            public int QuantityRemainingInMl => QuantityRequiredInMl - QuantityFulfilledInMl;

            [NotMapped]
            [Display(Name = "Fulfillment Percentage")]
            public decimal FulfillmentPercentage => QuantityRequiredInMl > 0
                ? (decimal)QuantityFulfilledInMl / QuantityRequiredInMl * 100
                : 0;

            [Required]
            [Display(Name = "Urgency Level")]
            public UrgencyLevel UrgencyLevel { get; set; }

            [Required]
            [Display(Name = "Required By Date")]
            [DataType(DataType.Date)]
            public DateTime RequiredByDate { get; set; }

            [NotMapped]
            [Display(Name = "Is Overdue")]
            public bool IsOverdue => DateTime.Now > RequiredByDate && Status != RequestStatus.Fulfilled;

            [Display(Name = "Status")]
            public RequestStatus Status { get; set; } = RequestStatus.Pending;

            [Required]
            [StringLength(200)]
            [Display(Name = "Reason for Request")]
            public string ReasonForRequest { get; set; }

            [Display(Name = "Fulfilled Date")]
            [DataType(DataType.DateTime)]
            public DateTime? FulfilledDate { get; set; }

            [StringLength(100)]
            [Display(Name = "Approved By")]
            public string? ApprovedBy { get; set; }

            [Display(Name = "Approval Date")]
            [DataType(DataType.DateTime)]
            public DateTime? ApprovalDate { get; set; }

            [StringLength(1000)]
            public string? Notes { get; set; }

            // Navigation Properties
            [ForeignKey("RecipientId")]
            public virtual Recipient? Recipient { get; set; }

            public virtual ICollection<BloodInventory>? AllocatedBloodUnits { get; set; }
        }
    }
}
}
