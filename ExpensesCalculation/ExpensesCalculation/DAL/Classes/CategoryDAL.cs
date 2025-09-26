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
    public class CategoryDAL : ICategoryDAL
    {
        private readonly IConfiguration configuration;
        private readonly ILogger<CategoryDAL> _logger;
        private readonly string connString;
        public CategoryDAL(IConfiguration _configuration, ILogger<CategoryDAL> logger)
        {
            configuration = _configuration;
            _logger = logger;
            connString = _configuration.GetConnectionString("ConnectionString");
        }

        public async Task<List<ExpensesModel>> GetExpensesByCategoryAsync(int year, int month, int account, int category, int userId)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                using (var cmd = new SqlCommand(SPConstants.GetExpensesByCategory, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@account", account);
                    cmd.Parameters.AddWithValue("@categoryId", category);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    var da = new SqlDataAdapter(cmd);
                    var ds = new DataSet();
                    await Task.Run(() => da.Fill(ds));
                    var dt = ds.Tables[0];
                    return DataTableConvertor.ConvertDataTable<ExpensesModel>(dt);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting expenses by category");
                return new List<ExpensesModel>();
            }
        }

        public async Task<List<CategoryModel>> GetExpenseCategoryWiseAsync(int year, int month, int account, int category, int userId)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                using (var cmd = new SqlCommand(SPConstants.GetExpenseCategoryWise, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@account", account);
                    cmd.Parameters.AddWithValue("@categoryId", category);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    var da = new SqlDataAdapter(cmd);
                    var ds = new DataSet();
                    await Task.Run(() => da.Fill(ds));
                    var dt = ds.Tables[0];
                    return DataTableConvertor.ConvertDataTable<CategoryModel>(dt);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting expense category wise");
                return new List<CategoryModel>();
            }
        }

        public List<ExpensesModel> GetExpensesByCategory(int year, int month, int account, int category, int userId)
        {
            // Call the async version and wait synchronously
            return GetExpensesByCategoryAsync(year, month, account, category, userId).GetAwaiter().GetResult();
        }

        public List<CategoryModel> GetExpenseCategoryWise(int year, int month, int account, int category, int userId)
        {
            // Call the async version and wait synchronously
            return GetExpenseCategoryWiseAsync(year, month, account, category, userId).GetAwaiter().GetResult();
        }
    }
}
