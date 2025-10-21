namespace BloodConnect.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    
    
        public class Donor
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int DonorID { get; set; }

            [Required(ErrorMessage = "Name is required")]
            [StringLength(100)]
            [Display(Name = "Donor Name")]
            public string Name { get; set; }

            [Required(ErrorMessage = "Contact information is required")]
            [StringLength(100)]
            [Display(Name = "Contact Info")]
            public string ContactInfo { get; set; }

            [Required(ErrorMessage = "Email is required")]
            [StringLength(100)]
            [EmailAddress(ErrorMessage = "Invalid email address")]
            [Display(Name = "Email Address")]
            public string Email { get; set; }

            [Display(Name = "Medical History")]
            public string? MedicalHistory { get; set; }

            // Navigation property
            public virtual ICollection<BloodDonation> BloodDonations { get; set; }
        }
    }
}
