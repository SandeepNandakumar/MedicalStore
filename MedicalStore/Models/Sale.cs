using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MedicalStore.Models
{
    // Represents one sale of a medicine.
    public class Sale
    {
        [Key]
        public int Id { get; set; } // Unique ID for this sale.

        [Range(1, int.MaxValue)]
        public int MedicineId { get; set; } // ID of the medicine that was sold.

        [Range(1, int.MaxValue)]
        public int QuantitySold { get; set; } // Number of units sold; must be at least one.

        [Precision(18, 2)]
        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal UnitPrice { get; set; } // Price for one unit when it was sold.

        [Precision(18, 2)]
        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal TotalAmount { get; set; } // Total cost for this sale.

        [Required]
        public DateTime SaleDate { get; set; } // Date and time when the sale took place.
    }
}
