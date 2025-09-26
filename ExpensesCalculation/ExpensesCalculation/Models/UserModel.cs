using System.ComponentModel.DataAnnotations;

namespace ExpensesCalculation.Models
{
    public class UserModel
    {
        public int? UserId { get; set; }
        [Required]
        public string? UserName { get; set; }
        [Required]
        public string? Password { get; set; }

    }
}
