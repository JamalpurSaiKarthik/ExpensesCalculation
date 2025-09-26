using ExpensesCalculation.Models;

namespace ExpensesCalculation.Services.Interfaces
{
    public interface IExpensesService
    {
        Task<ExpensesCustomModel> GetExpensesAsync(int year, int month, int account, int userId);
        Task<ExpensesModel> GetExpenseByIdAsync(int id);
        Task<bool> UpdateExpenseAsync(ExpensesModel model);
        Task<bool> AddCashExpenseAsync(ExpensesModel model);
        Task<OptionsModel> GetOptionsModelAsync(string userId);
        Task<byte[]> ExportToExcelAsync(int year, int month, int account, int userId);
    }
}