using ExpensesCalculation.Models;

namespace ExpensesCalculation.DAL.Interfaces
{
    public interface IExpensesDAL
    {
        public ExpensesCustomModel GetExpenses(int year, int month, int account, int userId);

        public ExpensesModel GetExpensesById(int id);

        public bool UpdateExpense(ExpensesModel model);

        public bool AddCashExpense(ExpensesModel model);
    }
}
