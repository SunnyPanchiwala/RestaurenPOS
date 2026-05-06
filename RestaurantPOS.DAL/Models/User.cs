using System.ComponentModel.DataAnnotations;

namespace RestaurantPOS.DAL.Models
{
    /// <summary>
    /// User entity - represents an application user (Admin or Staff).
    /// </summary>
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Stores the hashed password (never store plaintext).
        /// </summary>
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// User role - "Admin" or "Staff".
        /// </summary>
        [Required, MaxLength(20)]
        public string Role { get; set; } = "Staff";
    }
}
