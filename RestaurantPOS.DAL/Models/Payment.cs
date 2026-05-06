using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantPOS.DAL.Models
{
    /// <summary>
    /// Payment record for an order. One order can have one Payment in this design.
    /// </summary>
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        public int OrderId { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Order? Order { get; set; }

        /// <summary>
        /// Cash, Card, UPI
        /// </summary>
        [Required, MaxLength(20)]
        public string Method { get; set; } = "Cash";

        /// <summary>
        /// Amount actually paid (= Order.TotalAmount in this build).
        /// </summary>
        [Column(TypeName = "decimal(12,2)")]
        public decimal Amount { get; set; }

        /// <summary>
        /// For cash: amount the customer handed over.
        /// </summary>
        [Column(TypeName = "decimal(12,2)")]
        public decimal Tendered { get; set; }

        /// <summary>
        /// For cash: change returned to the customer.
        /// </summary>
        [Column(TypeName = "decimal(12,2)")]
        public decimal ChangeAmount { get; set; }

        /// <summary>
        /// Optional reference (card txn id, UPI ref, etc.).
        /// </summary>
        [MaxLength(100)]
        public string? Reference { get; set; }

        public DateTime PaidAt { get; set; } = DateTime.Now;
    }
}
