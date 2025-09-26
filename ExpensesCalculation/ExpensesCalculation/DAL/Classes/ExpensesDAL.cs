using ExpensesCalculation.DAL.Interfaces;
using ExpensesCalculation.Models;
using ExpensesCalculation.Utilities.Constants;
using ExpensesCalculation.Utilities.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Threading.Tasks;

namespace ExpensesCalculation.DAL.Classes
{
    public class ExpensesDAL : IExpensesDAL
    {
        private readonly IConfiguration configuration;
        private readonly ILogger<ExpensesDAL> _logger;
        private readonly string connString;

        public ExpensesDAL(IConfiguration _configuration, ILogger<ExpensesDAL> logger)
        {
            configuration = _configuration;
            _logger = logger;
            connString = _configuration.GetConnectionString("ConnectionString");
        }

        public async Task<ExpensesCustomModel> GetExpensesAsync(int year, int month, int account, int userId)
        {
            var model = new ExpensesCustomModel();
            try
            {
                using (var con = new SqlConnection(connString))
                using (var cmd = new SqlCommand(SPConstants.GetExpenses, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@account", account);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    var da = new SqlDataAdapter(cmd);
                    var ds = new DataSet();
                    await Task.Run(() => da.Fill(ds));
                    var dt = ds.Tables[0];
                    model.ExpensesListModel = DataTableConvertor.ConvertDataTable<ExpensesModel>(dt);
                    model.TotalExpense = Convert.ToInt32(ds.Tables[1].Rows[0][0]);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting expenses");
            }
            return model;
        }

        public async Task<ExpensesModel> GetExpensesByIdAsync(int id)
        {
            ExpensesModel expense = null;
            try
            {
                using (var con = new SqlConnection(connString))
                using (var cmd = new SqlCommand(SPConstants.GetExpensesById, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    var da = new SqlDataAdapter(cmd);
                    var ds = new DataSet();
                    await Task.Run(() => da.Fill(ds));
                    var dt = ds.Tables[0];
                    expense = DataTableConvertor.ConvertDataTable<ExpensesModel>(dt)[0];
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting expense by id");
            }
            return expense;
        }

        public async Task<bool> UpdateExpenseAsync(ExpensesModel model)
        {
            bool isSucess = false;
            try
            {
                using (var connection = new SqlConnection(connString))
                using (var cmd = new SqlCommand(SPConstants.UpdateExpenseById, connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", model.Id);
                    cmd.Parameters.AddWithValue("@transactionRemarks", model.TransactionRemarks);
                    cmd.Parameters.AddWithValue("@withdrawlAmount", model.WithdrawlAmount);
                    cmd.Parameters.AddWithValue("@categoryId", model.CategoryId);
                    cmd.Parameters.AddWithValue("@categoryName", model.CategoryName);
                    cmd.Parameters.AddWithValue("@subCategory", model.SubCategory);
                    cmd.Parameters.AddWithValue("@comments", model.Comments);
                    SqlParameter outParam = cmd.Parameters.Add("@success", SqlDbType.Bit);
                    outParam.Direction = ParameterDirection.Output;
                    await connection.OpenAsync();
                    using (var sdr = await cmd.ExecuteReaderAsync())
                    {
                        while (await sdr.ReadAsync())
                        {
                            isSucess = (bool)sdr[0];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating expense");
            }
            return isSucess;
        }

        public async Task<bool> AddCashExpenseAsync(ExpensesModel model)
        {
            bool isInserted = false;
            try
            {
                using (var connection = new SqlConnection(connString))
                using (var cmd = new SqlCommand(SPConstants.AddExpense, connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@transactionDate", model.TransactionDate);
                    cmd.Parameters.AddWithValue("@transactionRemarks", model.TransactionRemarks);
                    cmd.Parameters.AddWithValue("@withdrawlAmount", model.WithdrawlAmount);
                    cmd.Parameters.AddWithValue("@subCategory", model.SubCategory);
                    cmd.Parameters.AddWithValue("@comments", model.Comments);
                    cmd.Parameters.AddWithValue("@userId", model.UserId);
                    cmd.Parameters.AddWithValue("@userAccountId", model.UserAccountId);
                    cmd.Parameters.AddWithValue("@month", model.Month);
                    cmd.Parameters.AddWithValue("@year", model.Year);
                    SqlParameter outParam = cmd.Parameters.Add("@success", SqlDbType.Bit);
                    outParam.Direction = ParameterDirection.Output;
                    await connection.OpenAsync();
                    using (var sdr = await cmd.ExecuteReaderAsync())
                    {
                        while (await sdr.ReadAsync())
                        {
                            isInserted = (bool)sdr[0];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding cash expense");
            }
            return isInserted;
        }

        public ExpensesCustomModel GetExpenses(int year, int month, int account, int userId)
        {
            // Call the async version and wait synchronously
            return GetExpensesAsync(year, month, account, userId).GetAwaiter().GetResult();
        }

        public ExpensesModel GetExpensesById(int id)
        {
            // Call the async version and wait synchronously
            return GetExpensesByIdAsync(id).GetAwaiter().GetResult();
        }

        public bool UpdateExpense(ExpensesModel model)
        {
            // Call the async version and wait synchronously
            return UpdateExpenseAsync(model).GetAwaiter().GetResult();
        }

        public bool AddCashExpense(ExpensesModel model)
        {
            // Call the async version and wait synchronously
            return AddCashExpenseAsync(model).GetAwaiter().GetResult();
        }
    }
}
