using ExpensesCalculation.Models;

namespace ExpensesCalculation.DAL.Interfaces
{
    public interface IUserDAL
    {
        int? isUserValid(string username, string password);
        List<YearModel> GetYears();
        List<MonthModel> GetMonths();
        List<CategoryModel> GetCategories();
        List<UserAccountModel> GetUserAccounts(int userId);
    }
}
