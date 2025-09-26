using System.ComponentModel.DataAnnotations;

namespace ExpensesCalculation.Models.Validations
{
    public class ExpenseValidator : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var expense = (ExpensesModel)validationContext.ObjectInstance;

            if (expense.WithdrawlAmount < 0)
            {
                return new ValidationResult("Withdrawal amount cannot be negative.");
            }

            if (expense.DepositAmount < 0)
            {
                return new ValidationResult("Deposit amount cannot be negative.");
            }

            if (string.IsNullOrWhiteSpace(expense.TransactionRemarks))
            {
                return new ValidationResult("Transaction remarks are required.");
            }

            return ValidationResult.Success;
        }
    }
}