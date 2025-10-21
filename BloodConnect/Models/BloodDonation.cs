using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodConnect.Models

    {
        public class BloodDonation
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int DonationID { get; set; }

            [Required]
            [ForeignKey("Donor")]
            public int DonorID { get; set; }

            [Required(ErrorMessage = "Blood type is required")]
            [StringLength(3)]
            [RegularExpression(@"^(A|B|AB|O)[+-]$", ErrorMessage = "Invalid blood type format")]
            [Display(Name = "Blood Type")]
            public string BloodType { get; set; }

            [Required(ErrorMessage = "Quantity is required")]
            [Range(0.01, 999.99, ErrorMessage = "Quantity must be between 0.01 and 999.99")]
            [Column(TypeName = "decimal(5,2)")]
            [Display(Name = "Quantity (units)")]
            public decimal Quantity { get; set; }

            [Required(ErrorMessage = "Donation date is required")]
            [DataType(DataType.Date)]
            [Display(Name = "Donation Date")]
            public DateTime DonationDate { get; set; }

            // Navigation property
            public virtual Donor Donor { get; set; }
        }
    }



