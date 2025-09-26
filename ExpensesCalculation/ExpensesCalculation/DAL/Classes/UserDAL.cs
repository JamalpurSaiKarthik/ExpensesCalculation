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
    public class UserDAL : IUserDAL
    {
        private readonly IConfiguration configuration;
        private readonly ILogger<UserDAL> _logger;
        private readonly string connString;
        public UserDAL(IConfiguration _configuration, ILogger<UserDAL> logger)
        {
            configuration = _configuration;
            _logger = logger;
            connString = _configuration.GetConnectionString("ConnectionString");
        }

        public async Task<int?> isUserValidAsync(string username, string password)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                using (var command = new SqlCommand(SPConstants.GetIsUserValid, con))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);
                    await con.OpenAsync();
                    var res = await command.ExecuteScalarAsync();
                    return res as int?;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating user");
                return null;
            }
        }

        public async Task<List<YearModel>> GetYearsAsync()
        {
            try
            {
                using (var con = new SqlConnection(connString))
                using (var cmd = new SqlCommand(SPConstants.GetYears, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    var da = new SqlDataAdapter(cmd);
                    var ds = new DataSet();
                    await Task.Run(() => da.Fill(ds));
                    var dt = ds.Tables[0];
                    return DataTableConvertor.ConvertDataTable<YearModel>(dt);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting years");
                return new List<YearModel>();
            }
        }

        public async Task<List<MonthModel>> GetMonthsAsync()
        {
            try
            {
                using (var con = new SqlConnection(connString))
                using (var cmd = new SqlCommand(SPConstants.GetMonths, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    var da = new SqlDataAdapter(cmd);
                    var ds = new DataSet();
                    await Task.Run(() => da.Fill(ds));
                    var dt = ds.Tables[0];
                    return DataTableConvertor.ConvertDataTable<MonthModel>(dt);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting months");
                return new List<MonthModel>();
            }
        }

        public async Task<List<CategoryModel>> GetCategoriesAsync()
        {
            try
            {
                using (var con = new SqlConnection(connString))
                using (var cmd = new SqlCommand(SPConstants.GetCategories, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    var da = new SqlDataAdapter(cmd);
                    var ds = new DataSet();
                    await Task.Run(() => da.Fill(ds));
                    var dt = ds.Tables[0];
                    return DataTableConvertor.ConvertDataTable<CategoryModel>(dt);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting categories");
                return new List<CategoryModel>();
            }
        }

        public async Task<List<UserAccountModel>> GetUserAccountsAsync(int userId)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                using (var cmd = new SqlCommand(SPConstants.GetUserAccounts, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@userId", userId);
                    var da = new SqlDataAdapter(cmd);
                    var ds = new DataSet();
                    await Task.Run(() => da.Fill(ds));
                    var dt = ds.Tables[0];
                    return DataTableConvertor.ConvertDataTable<UserAccountModel>(dt);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user accounts");
                return new List<UserAccountModel>();
            }
        }

        // Implement synchronous interface methods by calling their async counterparts and waiting for the result.
        public int? isUserValid(string username, string password)
        {
            return isUserValidAsync(username, password).GetAwaiter().GetResult();
        }

        public List<YearModel> GetYears()
        {
            return GetYearsAsync().GetAwaiter().GetResult();
        }

        public List<MonthModel> GetMonths()
        {
            return GetMonthsAsync().GetAwaiter().GetResult();
        }

        public List<CategoryModel> GetCategories()
        {
            return GetCategoriesAsync().GetAwaiter().GetResult();
        }

        public List<UserAccountModel> GetUserAccounts(int userId)
        {
            return GetUserAccountsAsync(userId).GetAwaiter().GetResult();
        }
    }
}
