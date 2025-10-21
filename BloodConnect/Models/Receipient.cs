using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodConnect.Models
{

    
        public class Recipient
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int RecipientID { get; set; }

            [Required(ErrorMessage = "Name is required")]
            [StringLength(100)]
            [Display(Name = "Recipient Name")]
            public string Name { get; set; }

            [Required(ErrorMessage = "Blood type is required")]
            [StringLength(3)]
            [RegularExpression(@"^(A|B|AB|O)[+-]$", ErrorMessage = "Invalid blood type format")]
            [Display(Name = "Blood Type Required")]
            public string BloodType { get; set; }

            [Required(ErrorMessage = "Quantity is required")]
            [Range(0.01, 999.99, ErrorMessage = "Quantity must be between 0.01 and 999.99")]
            [Column(TypeName = "decimal(5,2)")]
            [Display(Name = "Quantity Required (units)")]
            public decimal QuantityRequired { get; set; }

            [DataType(DataType.Date)]
            [Display(Name = "Request Date")]
            public DateTime RequestDate { get; set; } = DateTime.Now;

            [Display(Name = "Request Status")]
            public string Status { get; set; } = "Pending"; // Pending, Fulfilled, Cancelled
        }
    }

