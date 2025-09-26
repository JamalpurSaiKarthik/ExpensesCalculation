using System.ComponentModel.DataAnnotations;

namespace ExpensesCalculation.Models
{
    public class UserAccountModel
    {
        public int AccountId { get; set; }

        [Required(ErrorMessage = "Account name is required.")]
        [StringLength(100, ErrorMessage = "Account name cannot exceed 100 characters.")]
        public string? AccountName { get; set; }
    }
}
