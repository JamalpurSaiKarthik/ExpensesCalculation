using System.ComponentModel.DataAnnotations;

namespace ExpensesCalculation.Models
{
    public class ExpensesModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Value date is required.")]
        public string? ValueDate { get; set; }

        [Required(ErrorMessage = "Transaction date is required.")]
        public string? TransactionDate { get; set; }

        public string? ChequeNumber { get; set; }

        [Required(ErrorMessage = "Transaction remarks are required.")]
        [StringLength(200, ErrorMessage = "Remarks cannot exceed 200 characters.")]
        public string? TransactionRemarks { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Withdrawal amount must be non-negative.")]
        public int? WithdrawlAmount { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Deposit amount must be non-negative.")]
        public int? DepositAmount { get; set; }

        public int? Balance { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public int? CategoryId { get; set; }

        public string? CategoryName { get; set; }
        public string? SubCategory { get; set; }
        public string? Comments { get; set; }
        public int? UserId { get; set; }
        public int? UserAccountId { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool? IsActive { get; set; }
    }
}
