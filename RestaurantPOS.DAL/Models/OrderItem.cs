using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantPOS.DAL.Models
{
    /// <summary>
    /// OrderItem entity - represents a line item inside an Order.
    /// </summary>
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        public int OrderId { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Order? Order { get; set; }

        public int MenuItemId { get; set; }

        [ForeignKey(nameof(MenuItemId))]
        public MenuItem? MenuItem { get; set; }

        public int Quantity { get; set; }

        /// <summary>
        /// Snapshot of the unit price at the time of sale (so historic prices are preserved).
        /// </summary>
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [NotMapped]
        public decimal LineTotal => Price * Quantity;
    }
}
