using ExpensesCalculation.Models;

namespace ExpensesCalculation.DAL.Interfaces
{
    public interface ICategoryDAL
    {       
        List<ExpensesModel> GetExpensesByCategory(int year, int month, int account, int category, int userId);

        List<CategoryModel> GetExpenseCategoryWise(int year, int month, int account, int category, int userId);
    }
}
