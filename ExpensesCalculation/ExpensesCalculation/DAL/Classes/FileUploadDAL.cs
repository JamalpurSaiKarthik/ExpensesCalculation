using ExpensesCalculation.DAL.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Threading.Tasks;

namespace ExpensesCalculation.DAL.Classes
{
    public class FileUploadDAL : IFileUploadDAL
    {
        private readonly IConfiguration configuration;
        private readonly ILogger<FileUploadDAL> _logger;
        private readonly string connString;

        public FileUploadDAL(IConfiguration _configuration, ILogger<FileUploadDAL> logger)
        {
            configuration = _configuration;
            _logger = logger;
            connString = _configuration.GetConnectionString("ConnectionString");
        }

        public async Task<bool> uploadFileDataAsync(DataTable dt)
        {
            bool isSuccess = true;
            if (dt != null)
            {
                using (var connection = new SqlConnection(connString))
                using (var sqlBulkCopy = new SqlBulkCopy(connection))
                {
                    sqlBulkCopy.DestinationTableName = "[dbo].[Expenses]";
                    sqlBulkCopy.ColumnMappings.Add("ValueDate", "ValueDate");
                    sqlBulkCopy.ColumnMappings.Add("TransactionDate", "TransactionDate");
                    sqlBulkCopy.ColumnMappings.Add("ChequeNumber", "ChequeNumber");
                    sqlBulkCopy.ColumnMappings.Add("TransactionRemarks", "TransactionRemarks");
                    sqlBulkCopy.ColumnMappings.Add("WithdrawlAmount", "WithdrawlAmount");
                    sqlBulkCopy.ColumnMappings.Add("DepositAmount", "DepositAmount");
                    sqlBulkCopy.ColumnMappings.Add("Balance", "Balance");
                    sqlBulkCopy.ColumnMappings.Add("CategoryId", "CategoryId");
                    sqlBulkCopy.ColumnMappings.Add("CategoryName", "CategoryName");
                    sqlBulkCopy.ColumnMappings.Add("SubCategory", "SubCategory");
                    sqlBulkCopy.ColumnMappings.Add("Comments", "Comments");
                    sqlBulkCopy.ColumnMappings.Add("UserId", "UserId");
                    sqlBulkCopy.ColumnMappings.Add("UserAccountId", "UserAccountId");
                    sqlBulkCopy.ColumnMappings.Add("Month", "Month");
                    sqlBulkCopy.ColumnMappings.Add("Year", "Year");
                    sqlBulkCopy.ColumnMappings.Add("CreatedDate", "CreatedDate");
                    sqlBulkCopy.ColumnMappings.Add("ModifiedDate", "ModifiedDate");
                    sqlBulkCopy.ColumnMappings.Add("IsActive", "IsActive");

                    await connection.OpenAsync();
                    try
                    {
                        await Task.Run(() => sqlBulkCopy.WriteToServer(dt));
                    }
                    catch (Exception ex)
                    {
                        isSuccess = false;
                        _logger.LogError(ex, "Error uploading file data");
                    }
                    finally
                    {
                        sqlBulkCopy.Close();
                    }
                }
            }
            return isSuccess;
        }

        // Add this method to implement the missing interface member
        public bool uploadFileData(DataTable dt)
        {
            // Call the async method and wait for completion
            return uploadFileDataAsync(dt).GetAwaiter().GetResult();
        }
    }
}
