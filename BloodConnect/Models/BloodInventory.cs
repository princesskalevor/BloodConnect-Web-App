using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodConnect.Models
{
    
        public class BloodInventory
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int BloodUnitID { get; set; }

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

            [Required(ErrorMessage = "Expiration date is required")]
            [DataType(DataType.Date)]
            [Display(Name = "Expiration Date")]
            public DateTime ExpirationDate { get; set; }

            [Required(ErrorMessage = "Storage location is required")]
            [StringLength(50)]
            [Display(Name = "Storage Location")]
            public string StorageLocation { get; set; }

            [NotMapped]
            public bool IsExpired => ExpirationDate < DateTime.Now;

            [NotMapped]
            public int DaysUntilExpiration => (ExpirationDate - DateTime.Now).Days;
        }
    }

