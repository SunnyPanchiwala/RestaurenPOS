using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantPOS.DAL.Models
{
    /// <summary>
    /// Order entity - a customer order containing one or more order items.
    /// </summary>
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        /// <summary>
        /// Sum of (item.Price * item.Quantity) before tax / discount.
        /// </summary>
        [Column(TypeName = "decimal(12,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// Grand total = SubTotal + TaxAmount - DiscountAmount.
        /// </summary>
        [Column(TypeName = "decimal(12,2)")]
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Pending or Paid.
        /// </summary>
        [Required, MaxLength(20)]
        public string PaymentStatus { get; set; } = "Pending";

        // Navigation properties
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public Payment? Payment { get; set; }
    }
}
