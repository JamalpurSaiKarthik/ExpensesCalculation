using System.ComponentModel.DataAnnotations;

namespace ExpensesCalculation.Models
{
    public class MonthModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Month is required.")]
        [StringLength(20, ErrorMessage = "Month name cannot exceed 20 characters.")]
        public string? Month { get; set; }
    }
}
