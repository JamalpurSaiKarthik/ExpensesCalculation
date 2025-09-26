using System.ComponentModel.DataAnnotations;

namespace ExpensesCalculation.Models
{
    public class YearModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Year is required.")]
        [StringLength(10, ErrorMessage = "Year cannot exceed 10 characters.")]
        public string? Year { get; set; }
    }
}
