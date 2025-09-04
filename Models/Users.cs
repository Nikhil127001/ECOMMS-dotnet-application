using System.ComponentModel.DataAnnotations;

namespace ECOOMS.Models
{
    public class Users
    {
        [Key]
        public string UserId { get; set; } /* = Guid.NewGuid().ToString();  */
        [Required , MaxLength(50)]
        public string UserName { get; set; }
        [Required , MaxLength(50)]
        public string Password { get; set; }
        [Required , MaxLength(10)]
        public string Role { get; set; }
        [Required , MaxLength(50)]
        public string Email { get; set; }
    }
}
