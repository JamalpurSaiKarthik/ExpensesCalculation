using System.ComponentModel.DataAnnotations;

namespace ExpensesCalculation.Models
{
    public class CategoryModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
        public required string Category { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Expense must be non-negative.")]
        public int Expense { get; set; }

        [StringLength(100, ErrorMessage = "Subcategory cannot exceed 100 characters.")]
        public required string SubCategory { get; set; }
    }
}
